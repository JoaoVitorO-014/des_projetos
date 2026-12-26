'use strict';

// Regras e dados do jogo (inspirados no sistema de Ordem Paranormal, simplificados).

const ATRIBUTOS = { AGI: 'Agilidade', FOR: 'Força', INT: 'Intelecto', PRE: 'Presença', VIG: 'Vigor' };

// perícia -> atributo usado no teste
const PERICIAS = {
  'Atletismo': 'FOR', 'Luta': 'FOR',
  'Furtividade': 'AGI', 'Pontaria': 'AGI', 'Reflexos': 'AGI',
  'Investigação': 'INT', 'Medicina': 'INT', 'Ocultismo': 'INT', 'Tecnologia': 'INT',
  'Diplomacia': 'PRE', 'Intimidação': 'PRE', 'Percepção': 'PRE', 'Vontade': 'PRE',
  'Fortitude': 'VIG',
};

const CLASSES = {
  combatente: {
    nome: 'Combatente', desc: 'treinado para enfrentar o paranormal de frente. muita vida, pouca sanidade.',
    pv: 20, pvVig: 4, pvNex: 4, pe: 2, peNex: 2, san: 12, sanNex: 3,
    pericias: ['Luta', 'Pontaria', 'Fortitude', 'Reflexos'],
    rituais: [],
  },
  especialista: {
    nome: 'Especialista', desc: 'investigador versátil, com perícias para quase tudo.',
    pv: 16, pvVig: 3, pvNex: 3, pe: 3, peNex: 3, san: 16, sanNex: 4,
    pericias: ['Investigação', 'Percepção', 'Furtividade', 'Tecnologia'],
    rituais: [],
  },
  ocultista: {
    nome: 'Ocultista', desc: 'estuda o outro lado e conjura rituais. frágil, mas mentalmente firme.',
    pv: 12, pvVig: 2, pvNex: 2, pe: 4, peNex: 4, san: 20, sanNex: 5,
    pericias: ['Ocultismo', 'Vontade', 'Investigação', 'Medicina'],
    rituais: ['cicatrizacao', 'eletrocussao'],
  },
};

const ORIGENS = {
  academico: { nome: 'Acadêmico', pericias: ['Investigação', 'Ocultismo'] },
  policial: { nome: 'Policial', pericias: ['Pontaria', 'Percepção'] },
  saude: { nome: 'Profissional da Saúde', pericias: ['Medicina', 'Vontade'] },
  investigador: { nome: 'Detetive Particular', pericias: ['Investigação', 'Percepção'] },
  religioso: { nome: 'Religioso', pericias: ['Vontade', 'Diplomacia'] },
  atleta: { nome: 'Atleta', pericias: ['Atletismo', 'Reflexos'] },
  hacker: { nome: 'T.I.', pericias: ['Tecnologia', 'Investigação'] },
  criminoso: { nome: 'Ex-criminoso', pericias: ['Furtividade', 'Intimidação'] },
};

const ELEMENTOS = {
  Sangue: { cor: '#c4142f', desc: 'dor, obsessão e carne' },
  Morte: { cor: '#8b8b8b', desc: 'lodo, tempo e decadência' },
  Conhecimento: { cor: '#d9a520', desc: 'sigilos, segredos e memória' },
  Energia: { cor: '#9b4dff', desc: 'caos, eletricidade e mudança' },
  Medo: { cor: '#f2f2f2', desc: 'o inominável' },
};

// tipos: cura (recupera PV na hora), bonus (+5 no próximo teste das perícias listadas),
// ataque (vira uma ação narrada pelo mestre, com teste de Ocultismo)
const RITUAIS = {
  cicatrizacao: { nome: 'Cicatrização', elemento: 'Morte', custo: 2, tipo: 'cura',
    desc: 'acelera o tempo da carne ferida. recupera 2d6+2 PV.' },
  armaAtroz: { nome: 'Amaldiçoar Arma', elemento: 'Sangue', custo: 1, tipo: 'bonus', pericias: ['Luta', 'Pontaria'],
    desc: 'sua arma pulsa e sangra. +5 no próximo teste de Luta ou Pontaria.' },
  terceiroOlho: { nome: 'Terceiro Olho', elemento: 'Conhecimento', custo: 1, tipo: 'bonus', pericias: ['Investigação', 'Percepção', 'Ocultismo'],
    desc: 'sigilos dourados nos olhos revelam o oculto. +5 no próximo teste de Investigação, Percepção ou Ocultismo.' },
  eletrocussao: { nome: 'Eletrocussão', elemento: 'Energia', custo: 2, tipo: 'ataque',
    desc: 'um raio roxo e caótico salta de suas mãos contra o alvo.' },
  decadencia: { nome: 'Decadência', elemento: 'Morte', custo: 2, tipo: 'ataque',
    desc: 'o toque espiralado envelhece e apodrece aquilo que atinge.' },
  sangueFerro: { nome: 'Sangue de Ferro', elemento: 'Sangue', custo: 1, tipo: 'bonus', pericias: ['Fortitude', 'Atletismo', 'Vontade'],
    desc: 'seu sangue endurece. +5 no próximo teste de Fortitude, Atletismo ou Vontade.' },
};

// ---------- schemas das respostas do gemini ----------
const S_OPCAO = {
  type: 'OBJECT',
  properties: {
    texto: { type: 'STRING' },
    pericia: { type: 'STRING', enum: Object.keys(PERICIAS) },
    dt: { type: 'INTEGER' },
  },
  required: ['texto', 'pericia', 'dt'],
};

const SCHEMA_CASO = {
  type: 'OBJECT',
  properties: {
    titulo: { type: 'STRING' },
    local: { type: 'STRING' },
    elemento: { type: 'STRING', enum: Object.keys(ELEMENTOS) },
    briefing: { type: 'STRING' },
    narrativa: { type: 'STRING' },
    opcoes: { type: 'ARRAY', items: S_OPCAO },
  },
  required: ['titulo', 'local', 'elemento', 'briefing', 'narrativa', 'opcoes'],
};

const SCHEMA_CENA = {
  type: 'OBJECT',
  properties: {
    narrativa: { type: 'STRING' },
    efeitos: {
      type: 'OBJECT',
      properties: { pv: { type: 'INTEGER' }, san: { type: 'INTEGER' }, pe: { type: 'INTEGER' } },
    },
    pista: { type: 'STRING' },
    opcoes: { type: 'ARRAY', items: S_OPCAO },
    fim: { type: 'STRING', enum: ['continua', 'vitoria', 'derrota'] },
  },
  required: ['narrativa', 'efeitos', 'pista', 'opcoes', 'fim'],
};
