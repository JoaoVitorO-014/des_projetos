'use strict';

const SAVE_KEY = 'ordoRealitas.v1';
const MAX_CENAS = 10;

// =====================================================================
//  estado
// =====================================================================
function novoRascunho() {
  return { nome: '', classe: 'especialista', origem: 'investigador', attrs: { AGI: 1, FOR: 1, INT: 1, PRE: 1, VIG: 1 } };
}
function estadoInicial() {
  return { tela: 'criacao', agente: null, missao: null, arquivo: [], rascunho: novoRascunho(), escolhaEvo: null };
}

let E = carregar() || estadoInicial();
let carregando = false;
let erro = null;
let confirmar = null;     // ação aguardando confirmação ("abandonar", "apagar")
let digitando = null;     // timer do efeito de máquina de escrever

function carregar() {
  try { return JSON.parse(localStorage.getItem(SAVE_KEY)); } catch { return null; }
}
function salvar() {
  try { localStorage.setItem(SAVE_KEY, JSON.stringify(E)); } catch { /* sem armazenamento */ }
}

// =====================================================================
//  utilidades e regras
// =====================================================================
const $ = id => document.getElementById(id);
const rand = n => Math.floor(Math.random() * n);
const d = lados => 1 + rand(lados);
const clamp = (v, a, b) => Math.max(a, Math.min(b, v));
const pick = arr => arr[rand(arr.length)];
const esc = s => String(s ?? '').replace(/[&<>"']/g, c => ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' }[c]));

function treinadas(ag) {
  return [...new Set([...CLASSES[ag.classe].pericias, ...ORIGENS[ag.origem].pericias, ...ag.extras])];
}

function maximos(ag) {
  const c = CLASSES[ag.classe];
  const niveis = Math.floor(ag.nex / 5) - 1;
  return {
    pv: c.pv + ag.attrs.VIG * c.pvVig + niveis * (c.pvNex + ag.attrs.VIG),
    pe: c.pe + ag.attrs.PRE + niveis * (c.peNex + Math.ceil(ag.attrs.PRE / 2)),
    san: c.san + niveis * c.sanNex,
  };
}

// teste no estilo ordem paranormal: rola d20s igual ao atributo e fica com o maior
// (atributo 0 = rola 2d20 e fica com o menor). perícia treinada soma +5.
function rolar(pericia) {
  const ag = E.agente;
  const m = E.missao;
  const attr = PERICIAS[pericia];
  const valor = ag.attrs[attr];
  const dados = Array.from({ length: valor > 0 ? valor : 2 }, () => d(20));
  const escolhido = valor > 0 ? Math.max(...dados) : Math.min(...dados);
  const treino = treinadas(ag).includes(pericia) ? 5 : 0;
  let bonus = 0, bonusNome = '';
  if (m.bonus && m.bonus.pericias.includes(pericia)) {
    bonus = 5;
    bonusNome = m.bonus.nome;
    m.bonus = null;
  }
  return { pericia, attr, valor, dados, escolhido, treino, bonus, bonusNome, total: escolhido + treino + bonus };
}

function descreverRolagem(r) {
  let t = `${r.pericia}: total ${r.total} (d20=${r.escolhido}${r.treino ? ', +5 treinado' : ''}${r.bonus ? `, +5 ${r.bonusNome}` : ''})`;
  if (r.escolhido === 20) t += ' — 20 NATURAL, sucesso crítico';
  if (r.escolhido === 1) t += ' — 1 NATURAL, desastre';
  return t;
}

// =====================================================================
//  prompts para o mestre (gemini)
// =====================================================================
function fichaTexto() {
  const ag = E.agente;
  const mx = maximos(ag);
  const attrs = Object.entries(ag.attrs).map(([k, v]) => `${k} ${v}`).join(', ');
  return `agente ${ag.nome}, ${CLASSES[ag.classe].nome.toLowerCase()} (${ORIGENS[ag.origem].nome.toLowerCase()}), NEX ${ag.nex}%. ` +
    `atributos: ${attrs}. perícias treinadas: ${treinadas(ag).join(', ')}. ` +
    `estado: PV ${ag.pv}/${mx.pv}, SAN ${ag.san}/${mx.san}, PE ${ag.pe}/${mx.pe}.`;
}

const REGRAS_OPCOES =
  '- "opcoes": exatamente 3 ações possíveis e bem diferentes entre si (ex.: investigar, conversar, se esconder, lutar, ' +
  'usar tecnologia, resistir mentalmente), cada uma com a perícia mais adequada e uma DT entre 10 (fácil) e 25 (muito difícil). ' +
  'escreva "texto" como uma ação curta no infinitivo.';

function promptCaso(elemento) {
  const anteriores = E.arquivo.slice(-6).map(a => a.titulo).join('; ') || 'nenhum';
  return `inicie um NOVO caso para este agente da ordo realitas.
${fichaTexto()}
elemento predominante da ameaça: ${elemento}.
casos já investigados (não repita): ${anteriores}.
regras:
- "titulo": nome do caso, curto e intrigante. "local": cidade/lugar real do brasil e o ponto exato.
- "briefing": 2 a 3 frases da ordem explicando o chamado (o que se sabe, sem revelar a ameaça).
- "narrativa": 3 a 5 frases com a chegada do agente ao local e a primeira situação estranha.
${REGRAS_OPCOES}
- dificuldade proporcional ao NEX do agente (NEX baixo = ameaças menores).`;
}

function promptCena(acao, r, livre) {
  const m = E.missao;
  const prox = m.cena + 1;
  const julgamento = livre
    ? `teste de ${descreverRolagem(r)}. esta foi uma ação livre: escolha você uma DT justa (10 a 25), decida se foi sucesso ou falha e deixe isso claro na narração.`
    : `teste de ${descreverRolagem(r)} contra DT ${r.dt} → ${r.total >= r.dt ? 'SUCESSO' : 'FALHA'}.`;
  let ritmo = 'desenvolva a investigação, revelando aos poucos a ameaça.';
  if (prox >= 6) ritmo = 'conduza a história ao confronto final com a ameaça.';
  if (prox >= MAX_CENAS) ritmo = 'esta é a ÚLTIMA cena: encerre o caso agora com "vitoria" ou "derrota", de acordo com o resultado.';
  return `cena ${prox}. o agente decide: "${acao}".
${julgamento}
${fichaTexto()}
pistas reunidas: ${m.pistas.join(' | ') || 'nenhuma'}.
narre a consequência da ação (respeitando o resultado do teste) e continue até um novo momento de decisão. ${ritmo}
regras:
- "narrativa": 3 a 5 frases.
- "efeitos": mudanças de PV, SAN e PE. falhas costumam custar PV (-1 a -8, em combate) ou SAN (-1 a -6, ao presenciar o paranormal). sucessos raramente causam perda. use 0 quando nada mudar.
- "pista": uma nova pista curta se o agente descobriu algo importante nesta cena, senão "".
${REGRAS_OPCOES}
- "fim": "continua" normalmente; "vitoria" quando a ameaça for contida, banida ou destruída; "derrota" se o agente fugir ou o ritual dos cultistas se completar. se não for "continua", a narrativa é o desfecho e "opcoes" deve ser [].`;
}

// =====================================================================
//  missão
// =====================================================================
function historicoCortado(h) {
  return h.length > 16 ? [...h.slice(0, 2), ...h.slice(-14)] : h;
}

function novaMissao() {
  const ag = E.agente;
  const mx = maximos(ag);
  Object.assign(ag, { pv: mx.pv, san: mx.san, pe: mx.pe });
  const elemento = Math.random() < 0.07 ? 'Medo' : pick(['Sangue', 'Morte', 'Conhecimento', 'Energia']);
  E.missao = {
    caso: null, cena: 0, historico: [], pistas: [], feed: [], opcoes: [], bonus: null, fim: null,
    pendente: { tipo: 'caso', prompt: promptCaso(elemento) },
  };
  E.tela = 'missao';
  pedir();
}

async function pedir() {
  const m = E.missao;
  if (!m?.pendente || carregando) return;
  carregando = true;
  erro = null;
  render();
  const { tipo, prompt } = m.pendente;
  try {
    const turno = { role: 'user', parts: [{ text: prompt }] };
    const bruto = await Gemini.gerar([...historicoCortado(m.historico), turno], tipo === 'caso' ? SCHEMA_CASO : SCHEMA_CENA);
    m.historico.push(turno, { role: 'model', parts: [{ text: bruto }] });
    m.pendente = null;
    if (tipo === 'caso') processarCaso(JSON.parse(bruto));
    else processarCena(JSON.parse(bruto));
  } catch (e) {
    console.error(e);
    erro = e.message;
  }
  carregando = false;
  salvar();
  render();
}

function limparOpcoes(ops) {
  return (ops || []).slice(0, 3).map(o => ({
    texto: String(o.texto || 'agir'),
    pericia: PERICIAS[o.pericia] ? o.pericia : 'Percepção',
    dt: clamp(Math.round(Number(o.dt) || 15), 5, 30),
  }));
}

function processarCaso(r) {
  const m = E.missao;
  m.caso = {
    titulo: r.titulo, local: r.local,
    elemento: ELEMENTOS[r.elemento] ? r.elemento : 'Sangue',
    briefing: r.briefing,
  };
  m.cena = 1;
  m.feed.push({ tipo: 'briefing', texto: r.briefing, novo: true });
  m.feed.push({ tipo: 'narrativa', texto: r.narrativa, novo: true });
  m.opcoes = limparOpcoes(r.opcoes);
}

function processarCena(r) {
  const m = E.missao;
  const ag = E.agente;
  const mx = maximos(ag);
  m.cena++;
  m.feed.push({ tipo: 'narrativa', texto: r.narrativa, novo: true });

  // efeitos com limites (o mestre pode exagerar)
  const ef = r.efeitos || {};
  const mud = {
    pv: clamp(Math.round(Number(ef.pv) || 0), -10, 6),
    san: clamp(Math.round(Number(ef.san) || 0), -8, 4),
    pe: clamp(Math.round(Number(ef.pe) || 0), -3, 3),
  };
  const partes = [];
  for (const k of ['pv', 'san', 'pe']) {
    const antes = ag[k];
    ag[k] = clamp(ag[k] + mud[k], 0, mx[k]);
    const dif = ag[k] - antes;
    if (dif) partes.push(`${dif > 0 ? '+' : ''}${dif} ${k.toUpperCase()}`);
  }
  if (partes.length) m.feed.push({ tipo: 'efeito', texto: partes.join('   '), ruim: mud.pv + mud.san < 0 });

  const pista = String(r.pista || '').trim();
  if (pista && !m.pistas.includes(pista)) {
    m.pistas.push(pista);
    m.feed.push({ tipo: 'pista', texto: pista });
  }

  m.opcoes = limparOpcoes(r.opcoes);

  if (ag.pv <= 0) return encerrarCom('morte', 'seu corpo cede. a última coisa que você ouve é o sussurro do outro lado.');
  if (ag.san <= 0) return encerrarCom('loucura', 'sua mente se parte. o outro lado agora mora dentro de você. a ordem terá que te conter.');
  if (r.fim === 'vitoria' || r.fim === 'derrota') m.fim = r.fim;
  else if (m.cena > MAX_CENAS) m.fim = 'derrota';
  if (!m.fim && !m.opcoes.length) m.opcoes = limparOpcoes([{ texto: 'seguir em frente com cautela', pericia: 'Percepção', dt: 15 }]);
}

function encerrarCom(fim, texto) {
  const m = E.missao;
  m.fim = fim;
  m.opcoes = [];
  m.feed.push({ tipo: 'efeito', texto, ruim: true });
}

function agir(acao, pericia, dt, livre) {
  const m = E.missao;
  if (carregando || m.fim || m.pendente) return;
  const r = rolar(pericia);
  r.dt = dt;
  m.feed.push({ tipo: 'acao', texto: acao });
  m.feed.push({ tipo: 'rolagem', r, livre, novo: true });
  m.opcoes = [];
  m.pendente = { tipo: 'cena', prompt: promptCena(acao, r, livre) };
  pedir();
}

function usarRitual(id) {
  const rit = RITUAIS[id];
  const ag = E.agente;
  const m = E.missao;
  if (carregando || m.fim || ag.pe < rit.custo) return;
  ag.pe -= rit.custo;
  m.feed.push({ tipo: 'ritual', texto: `você conjura ${rit.nome} (${rit.elemento}) — -${rit.custo} PE`, elemento: rit.elemento });
  if (rit.tipo === 'cura') {
    const cura = d(6) + d(6) + 2;
    const antes = ag.pv;
    ag.pv = Math.min(maximos(ag).pv, ag.pv + cura);
    m.feed.push({ tipo: 'efeito', texto: `+${ag.pv - antes} PV` });
  } else if (rit.tipo === 'bonus') {
    m.bonus = { nome: rit.nome, pericias: rit.pericias };
    m.feed.push({ tipo: 'efeito', texto: `+5 no próximo teste de ${rit.pericias.join(', ')}` });
  } else {
    agir(`conjurar o ritual ${rit.nome} (${rit.elemento}): ${rit.desc}`, 'Ocultismo', 0, true);
    return;
  }
  salvar();
}

function encerrarMissao() {
  const m = E.missao;
  const ag = E.agente;
  E.arquivo.push({
    titulo: m.caso?.titulo || 'caso sem nome', local: m.caso?.local || '', elemento: m.caso?.elemento || 'Medo',
    agente: ag.nome, resultado: m.fim, pistas: m.pistas.length,
  });
  E.missao = null;
  if (m.fim === 'vitoria') {
    ag.nex = Math.min(99, ag.nex + 5);
    ag.casos++;
    E.tela = 'evolucao';
  } else if (m.fim === 'morte' || m.fim === 'loucura') {
    E.tela = 'fim';
    E.ultimoFim = m.fim;
  } else {
    E.tela = 'qg';
  }
}

// =====================================================================
//  ações dos botões
// =====================================================================
const ACOES = {
  // ----- criação -----
  classe(id) { E.rascunho.classe = id; },
  origem(id) { E.rascunho.origem = id; },
  attr(arg) {
    const [k, s] = arg.split(':');
    const a = E.rascunho.attrs;
    const soma = Object.values(a).reduce((x, y) => x + y, 0);
    if (s === '+' && a[k] < 3 && soma < 9) a[k]++;
    if (s === '-' && a[k] > 0) a[k]--;
  },
  criar() {
    const r = E.rascunho;
    const nome = $('nome')?.value.trim() || r.nome.trim();
    const soma = Object.values(r.attrs).reduce((x, y) => x + y, 0);
    if (!nome || soma !== 9) return;
    const ag = { nome, classe: r.classe, origem: r.origem, attrs: { ...r.attrs }, nex: 5, casos: 0, extras: [], rituais: [...CLASSES[r.classe].rituais] };
    Object.assign(ag, { pv: 0, san: 0, pe: 0 });
    const mx = maximos(ag);
    Object.assign(ag, mx);
    E.agente = ag;
    E.rascunho = novoRascunho();
    E.tela = 'qg';
  },

  // ----- qg -----
  missao() { novaMissao(); },
  apagar(arg) {
    if (arg !== 'sim') { confirmar = 'apagar'; return; }
    confirmar = null;
    localStorage.removeItem(SAVE_KEY);
    E = estadoInicial();
  },
  cancelar() { confirmar = null; },

  // ----- missão -----
  opcao(i) {
    const o = E.missao.opcoes[Number(i)];
    if (o) agir(o.texto, o.pericia, o.dt, false);
  },
  livre() {
    const texto = $('acaoLivre')?.value.trim();
    const pericia = $('periciaLivre')?.value;
    if (!texto || !PERICIAS[pericia]) return;
    agir(texto, pericia, 0, true);
  },
  ritual(id) { usarRitual(id); },
  repetir() { pedir(); },
  abandonar(arg) {
    if (arg !== 'sim') { confirmar = 'abandonar'; return; }
    confirmar = null;
    if (!E.missao.caso) { E.missao = null; E.tela = 'qg'; return; }
    encerrarCom('derrota', 'você abandona o caso. alguém vai pagar pelo que ficou para trás.');
  },
  encerrar() { encerrarMissao(); },
  pular() { pularDigitacao(); },

  // ----- evolução -----
  evoAttr(k) {
    if (E.agente.attrs[k] >= 5) return;
    E.agente.attrs[k]++;
    E.tela = 'qg';
  },
  evoRitual(id) {
    if (!E.agente.rituais.includes(id)) E.agente.rituais.push(id);
    E.tela = 'qg';
  },
  evoPericia(p) {
    if (!E.agente.extras.includes(p)) E.agente.extras.push(p);
    E.tela = 'qg';
  },

  // ----- fim -----
  novoAgente() {
    E.agente = null;
    E.tela = 'criacao';
  },
};

document.addEventListener('click', ev => {
  const b = ev.target.closest('[data-acao]');
  if (!b || b.disabled) return;
  ACOES[b.dataset.acao]?.(b.dataset.arg);
  salvar();
  render();
});
document.addEventListener('keydown', ev => {
  if (ev.key === 'Enter' && ev.target.id === 'acaoLivre') { ACOES.livre(); salvar(); render(); }
});
document.addEventListener('input', ev => {
  if (ev.target.id === 'nome') { E.rascunho.nome = ev.target.value; atualizarBotaoCriar(); }
});

// =====================================================================
//  interface
// =====================================================================
function barra(rotulo, v, max, classe) {
  return `<div class="barra ${classe}"><div class="enchimento" style="width:${max ? (v / max) * 100 : 0}%"></div>` +
    `<span>${rotulo}</span><b>${v}/${max}</b></div>`;
}

function fichaHTML() {
  const ag = E.agente;
  const mx = maximos(ag);
  const tr = treinadas(ag);
  return `<div class="ficha">
    <div class="ficha-topo"><h2>${esc(ag.nome)}</h2>
      <span>${CLASSES[ag.classe].nome} · ${ORIGENS[ag.origem].nome}</span>
      <span class="nex">NEX ${ag.nex}%</span></div>
    ${barra('PV', ag.pv, mx.pv, 'pv')}${barra('SAN', ag.san, mx.san, 'san')}${barra('PE', ag.pe, mx.pe, 'pe')}
    <div class="attrs">${Object.entries(ag.attrs).map(([k, v]) => `<div><small>${k}</small><b>${v}</b></div>`).join('')}</div>
    <h4>perícias treinadas</h4><p class="lista">${tr.join(' · ')}</p>
    ${ag.rituais.length ? `<h4>rituais</h4><p class="lista">${ag.rituais.map(r => `<span style="color:${ELEMENTOS[RITUAIS[r].elemento].cor}">${RITUAIS[r].nome}</span>`).join(' · ')}</p>` : ''}
  </div>`;
}

function render() {
  const telas = { criacao: telaCriacao, qg: telaQG, missao: telaMissao, evolucao: telaEvolucao, fim: telaFim };
  if (E.tela === 'missao' && !E.missao) E.tela = 'qg';
  $('app').innerHTML = (telas[E.tela] || telaQG)();
  if (E.tela === 'missao') posRenderMissao();
}

// ---------- criação ----------
function telaCriacao() {
  const r = E.rascunho;
  const soma = Object.values(r.attrs).reduce((x, y) => x + y, 0);
  const resta = 9 - soma;
  return `<header class="topo"><h1>ORDO REALITAS</h1><p>ficha de recrutamento · confidencial</p></header>
  <section class="papel">
    <label class="campo">nome do agente<input id="nome" maxlength="40" value="${esc(r.nome)}" placeholder="ex.: Arthur Cervero" autocomplete="off"></label>

    <h3>classe</h3>
    <div class="cartoes">${Object.entries(CLASSES).map(([id, c]) => `
      <button class="cartao ${r.classe === id ? 'sel' : ''}" data-acao="classe" data-arg="${id}">
        <b>${c.nome}</b><small>${c.desc}</small><small class="fraco">${c.pericias.join(', ')}${c.rituais.length ? ' + 2 rituais' : ''}</small>
      </button>`).join('')}</div>

    <h3>origem</h3>
    <div class="chips">${Object.entries(ORIGENS).map(([id, o]) => `
      <button class="chip ${r.origem === id ? 'sel' : ''}" data-acao="origem" data-arg="${id}" title="${o.pericias.join(', ')}">${o.nome}</button>`).join('')}</div>
    <p class="fraco">perícias da origem: ${ORIGENS[r.origem].pericias.join(', ')}</p>

    <h3>atributos <span class="fraco">— pontos restantes: ${resta}</span></h3>
    <p class="fraco">cada atributo é o número de d20 rolados nos testes (fica o maior). máximo 3 na criação; baixar um para 0 dá um ponto extra.</p>
    <div class="attrs-criacao">${Object.entries(ATRIBUTOS).map(([k, nome]) => `
      <div class="attr"><span>${nome}</span>
        <button class="mini" data-acao="attr" data-arg="${k}:-" ${r.attrs[k] <= 0 ? 'disabled' : ''}>−</button>
        <b>${r.attrs[k]}</b>
        <button class="mini" data-acao="attr" data-arg="${k}:+" ${r.attrs[k] >= 3 || resta <= 0 ? 'disabled' : ''}>+</button>
      </div>`).join('')}</div>

    <button id="btnCriar" class="btn grande" data-acao="criar" ${resta !== 0 || !r.nome.trim() ? 'disabled' : ''}>assinar a ficha e entrar para a Ordem</button>
  </section>`;
}
function atualizarBotaoCriar() {
  const b = $('btnCriar');
  if (!b) return;
  const soma = Object.values(E.rascunho.attrs).reduce((x, y) => x + y, 0);
  b.disabled = soma !== 9 || !E.rascunho.nome.trim();
}

// ---------- qg ----------
function telaQG() {
  const ag = E.agente;
  if (!ag) return telaCriacao();
  const arq = E.arquivo.slice().reverse();
  const rotulo = { vitoria: 'contido', derrota: 'fracasso', morte: 'agente morto', loucura: 'agente enlouqueceu' };
  return `<header class="topo"><h1>ORDO REALITAS</h1><p>quartel-general · São Paulo</p></header>
  <div class="grade">
    <aside>${fichaHTML()}</aside>
    <section class="papel">
      <h3>mesa do agente</h3>
      <p>${ag.casos ? `você já conteve ${ag.casos} ${ag.casos === 1 ? 'caso' : 'casos'}. o telefone não para de tocar.` : 'seu primeiro dia. o veríssimo deixou um envelope lacrado sobre a mesa.'}</p>
      <p class="fraco">ao aceitar um caso, você parte com PV, SAN e PE completos.</p>
      <button class="btn grande" data-acao="missao">abrir novo caso</button>

      <h3>arquivo de casos</h3>
      ${arq.length ? `<ul class="arquivo">${arq.map(a => `
        <li><span class="selo" style="--cor:${ELEMENTOS[a.elemento]?.cor || '#888'}">${esc(a.elemento)}</span>
        <b>${esc(a.titulo)}</b> <span class="fraco">— ${esc(a.local)} · ${esc(a.agente)} · ${rotulo[a.resultado] || a.resultado}</span></li>`).join('')}</ul>`
        : '<p class="fraco">nenhum caso arquivado.</p>'}

      <div class="rodape">${confirmar === 'apagar'
        ? 'apagar o agente e todo o arquivo? <button class="link" data-acao="apagar" data-arg="sim">sim</button> <button class="link" data-acao="cancelar">não</button>'
        : '<button class="link" data-acao="apagar">apagar tudo e recomeçar</button>'}</div>
    </section>
  </div>`;
}

// ---------- missão ----------
function feedHTML(it) {
  switch (it.tipo) {
    case 'briefing': return `<div class="briefing ${it.novo ? 'digitar' : ''}"><small>BRIEFING DA ORDEM</small><p data-texto="${esc(it.texto)}">${it.novo ? '' : esc(it.texto)}</p></div>`;
    case 'narrativa': return `<p class="narrativa ${it.novo ? 'digitar' : ''}" data-texto="${esc(it.texto)}">${it.novo ? '' : esc(it.texto)}</p>`;
    case 'acao': return `<p class="acao">› ${esc(it.texto)}</p>`;
    case 'rolagem': {
      const r = it.r;
      const dados = r.dados.map(v => `<span class="dado ${v === r.escolhido ? 'usado' : ''} ${v === 20 ? 'crit' : ''} ${v === 1 ? 'des' : ''}">${v}</span>`).join('');
      const extra = (r.treino ? ` + ${r.treino}` : '') + (r.bonus ? ` + ${r.bonus}` : '');
      const res = it.livre ? '<span class="fraco">o mestre julga</span>'
        : r.total >= r.dt ? `<b class="ok">SUCESSO</b> <span class="fraco">vs DT ${r.dt}</span>` : `<b class="falha">FALHA</b> <span class="fraco">vs DT ${r.dt}</span>`;
      return `<div class="rolagem ${it.novo ? 'rolando' : ''}"><span class="fraco">${r.pericia} (${r.attr} ${r.valor})</span> ${dados}<span>${r.escolhido}${extra} = <b>${r.total}</b></span> ${res}</div>`;
    }
    case 'efeito': return `<p class="efeito ${it.ruim ? 'ruim' : ''}">${esc(it.texto)}</p>`;
    case 'pista': return `<p class="pista">◆ pista: ${esc(it.texto)}</p>`;
    case 'ritual': return `<p class="ritual" style="--cor:${ELEMENTOS[it.elemento].cor}">✦ ${esc(it.texto)}</p>`;
    default: return '';
  }
}

function telaMissao() {
  const m = E.missao;
  const ag = E.agente;
  const caso = m.caso;
  const cor = caso ? ELEMENTOS[caso.elemento].cor : '#888';
  const animando = m.feed.some(f => f.novo && f.tipo !== 'rolagem');

  let controles = '';
  if (carregando) {
    controles = '<p class="carregando">a membrana treme… o mestre está escrevendo</p>';
  } else if (erro) {
    controles = `<p class="falha">o contato com a ordem falhou: ${esc(erro)}</p><button class="btn" data-acao="repetir">tentar novamente</button>` +
      (m.caso ? '' : ' <button class="link" data-acao="abandonar" data-arg="sim">voltar ao QG</button>');
  } else if (animando) {
    controles = '<button class="link" data-acao="pular">pular texto ›</button>';
  } else if (m.fim) {
    const titulo = { vitoria: 'caso contido', derrota: 'caso perdido', morte: 'agente morto em campo', loucura: 'agente perdido para o outro lado' }[m.fim];
    controles = `<div class="desfecho ${m.fim}"><h3>${titulo}</h3><button class="btn grande" data-acao="encerrar">${m.fim === 'vitoria' ? 'escrever o relatório' : 'encerrar'}</button></div>`;
  } else {
    const tr = treinadas(ag);
    controles = `<div class="opcoes">${m.opcoes.map((o, i) => `
      <button class="btn opcao" data-acao="opcao" data-arg="${i}">${esc(o.texto)}
        <small>${o.pericia}${tr.includes(o.pericia) ? ' ★' : ''} · ${PERICIAS[o.pericia]} ${ag.attrs[PERICIAS[o.pericia]]} · DT ${o.dt}</small></button>`).join('')}</div>
      <div class="livre">
        <input id="acaoLivre" maxlength="200" placeholder="ou descreva sua própria ação…" autocomplete="off">
        <select id="periciaLivre">${Object.keys(PERICIAS).map(p => `<option ${p === 'Percepção' ? 'selected' : ''}>${p}</option>`).join('')}</select>
        <button class="btn" data-acao="livre">agir</button>
      </div>
      ${ag.rituais.length ? `<div class="rituais">${ag.rituais.map(id => {
        const r = RITUAIS[id];
        return `<button class="btn ritual-btn" style="--cor:${ELEMENTOS[r.elemento].cor}" data-acao="ritual" data-arg="${id}" title="${esc(r.desc)}" ${ag.pe < r.custo ? 'disabled' : ''}>${r.nome}<small>${r.elemento} · ${r.custo} PE</small></button>`;
      }).join('')}</div>` : ''}
      ${m.bonus ? `<p class="fraco">ativo: ${m.bonus.nome} (+5 em ${m.bonus.pericias.join(', ')})</p>` : ''}
      <div class="rodape">${confirmar === 'abandonar'
        ? 'abandonar o caso? <button class="link" data-acao="abandonar" data-arg="sim">sim</button> <button class="link" data-acao="cancelar">não</button>'
        : '<button class="link" data-acao="abandonar">abandonar caso</button>'}</div>`;
  }

  return `<header class="topo missao-topo" style="--cor:${cor}">
      ${caso ? `<span class="selo" style="--cor:${cor}">${esc(caso.elemento)}</span><h1>${esc(caso.titulo)}</h1>
        <p>${esc(caso.local)} · cena ${Math.min(m.cena, MAX_CENAS)}</p>` : '<h1>abrindo o envelope…</h1>'}
    </header>
    <div class="grade">
      <aside>${fichaHTML()}
        <div class="pistas"><h4>pistas</h4>${m.pistas.length ? `<ol>${m.pistas.map(p => `<li>${esc(p)}</li>`).join('')}</ol>` : '<p class="fraco">nenhuma ainda.</p>'}</div>
      </aside>
      <section class="papel">
        <div id="feed" data-acao="pular">${m.feed.map(feedHTML).join('')}</div>
        <div id="controles">${controles}</div>
      </section>
    </div>`;
}

// efeito de máquina de escrever no primeiro texto novo
function posRenderMissao() {
  const m = E.missao;
  m.feed.forEach(f => { if (f.tipo === 'rolagem') f.novo = false; });
  const el = document.querySelector('.digitar [data-texto], p.digitar');
  const feed = $('feed');
  if (feed) feed.scrollTop = feed.scrollHeight;
  if (!el || digitando) return;
  const item = m.feed.find(f => f.novo);
  const texto = el.dataset.texto;
  let i = 0;
  digitando = setInterval(() => {
    i += 2;
    el.textContent = texto.slice(0, i);
    feed.scrollTop = feed.scrollHeight;
    if (i >= texto.length) {
      clearInterval(digitando);
      digitando = null;
      if (item) item.novo = false;
      render();
    }
  }, 18);
}
function pularDigitacao() {
  if (digitando) { clearInterval(digitando); digitando = null; }
  E.missao?.feed.forEach(f => { f.novo = false; });
}

// ---------- evolução ----------
function telaEvolucao() {
  const ag = E.agente;
  const novos = Object.keys(RITUAIS).filter(r => !ag.rituais.includes(r));
  const tr = treinadas(ag);
  const pers = Object.keys(PERICIAS).filter(p => !tr.includes(p));
  return `<header class="topo"><h1>CASO CONTIDO</h1><p>sua exposição paranormal aumentou · NEX ${ag.nex}%</p></header>
  <div class="grade">
    <aside>${fichaHTML()}</aside>
    <section class="papel">
      <p>a ordem arquiva o relatório. você não é mais a mesma pessoa que entrou naquele lugar. escolha <b>uma</b> evolução:</p>
      <h3>aumentar um atributo</h3>
      <div class="chips">${Object.entries(ATRIBUTOS).map(([k, n]) => `<button class="chip" data-acao="evoAttr" data-arg="${k}" ${ag.attrs[k] >= 5 ? 'disabled' : ''}>${n} ${ag.attrs[k]} → ${ag.attrs[k] + 1}</button>`).join('')}</div>
      ${novos.length ? `<h3>aprender um ritual</h3><div class="chips">${novos.map(id => {
        const r = RITUAIS[id];
        return `<button class="chip" style="border-color:${ELEMENTOS[r.elemento].cor}" data-acao="evoRitual" data-arg="${id}" title="${esc(r.desc)}">${r.nome} <small>(${r.elemento}, ${r.custo} PE)</small></button>`;
      }).join('')}</div>` : ''}
      ${pers.length ? `<h3>treinar uma perícia (+5)</h3><div class="chips">${pers.map(p => `<button class="chip" data-acao="evoPericia" data-arg="${p}">${p}</button>`).join('')}</div>` : ''}
    </section>
  </div>`;
}

// ---------- fim ----------
function telaFim() {
  const ag = E.agente;
  const morte = E.ultimoFim === 'morte';
  return `<header class="topo"><h1>${morte ? 'K.I.A.' : 'PERDIDO'}</h1><p>${esc(ag?.nome || '')} · NEX ${ag?.nex || 0}% · ${ag?.casos || 0} casos contidos</p></header>
  <section class="papel centro">
    <p>${morte ? 'a ordem recolhe o que sobrou e sela o relatório. seu nome vai para a parede dos que não voltaram.'
      : 'você ainda respira, mas o que olha pelos seus olhos já não é você. a ordem te leva para uma sala sem janelas.'}</p>
    <button class="btn grande" data-acao="novoAgente">recrutar novo agente</button>
  </section>`;
}

// =====================================================================
//  início
// =====================================================================
render();
// se fechou o jogo esperando o mestre, retoma o pedido
if (E.tela === 'missao' && E.missao?.pendente) pedir();
