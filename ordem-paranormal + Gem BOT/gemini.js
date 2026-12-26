'use strict';

// Cliente mínimo da API REST do Gemini, com conversa em vários turnos
// (o histórico da missão vai junto, para o mestre lembrar do que aconteceu).
const Gemini = (() => {
  const MESTRE =
    'você é o mestre de uma campanha de rpg investigativo de terror ambientada no universo de ordem paranormal. ' +
    'no brasil atual, a ordo realitas investiga e contém manifestações do outro lado — uma realidade paranormal separada ' +
    'da nossa pela membrana, que enfraquece com o medo humano. entidades, criaturas e rituais pertencem a 5 elementos: ' +
    'sangue (dor, obsessão, carne, emoções intensas, vermelho), morte (lodo preto, tempo distorcido, espirais, decadência), ' +
    'conhecimento (sigilos dourados, segredos, perda de identidade e memória), energia (caos, eletricidade, luz roxa, ' +
    'mudanças impossíveis) e medo (o elemento primordial, incompreensível, raríssimo). cultistas tentam romper a membrana ' +
    'com rituais e símbolos. ' +
    'estilo: narre em segunda pessoa, em português do brasil, com suspense e horror investigativo, detalhes sensoriais ' +
    'e frases diretas. cenários brasileiros reais e cotidianos (cidades, bairros, prédios, rodovias, interior). ' +
    'evite gore gratuito. nunca decida as ações do agente por ele. respeite sempre o resultado dos testes de dados.';

  async function gerar(contents, schema) {
    let erro;
    for (const modelo of CONFIG.MODELOS) {
      try {
        return await chamar(modelo, contents, schema);
      } catch (e) {
        erro = e;
        console.warn(`[gemini] ${modelo} falhou:`, e.message);
        if (e.status === 400 || e.status === 401 || e.status === 403) break; // chave/pedido inválido: não adianta trocar
      }
    }
    throw erro;
  }

  async function chamar(modelo, contents, schema) {
    const res = await fetch(`https://generativelanguage.googleapis.com/v1beta/models/${modelo}:generateContent`, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json', 'x-goog-api-key': CONFIG.GEMINI_API_KEY },
      body: JSON.stringify({
        systemInstruction: { parts: [{ text: MESTRE }] },
        contents,
        generationConfig: { temperature: 1.05, responseMimeType: 'application/json', responseSchema: schema },
      }),
    });
    if (!res.ok) {
      const e = new Error(`HTTP ${res.status}: ${(await res.text()).slice(0, 300)}`);
      e.status = res.status;
      throw e;
    }
    const data = await res.json();
    const texto = (data.candidates?.[0]?.content?.parts || []).map(p => p.text || '').join('').trim();
    if (!texto) throw new Error('resposta vazia do gemini');
    JSON.parse(texto); // garante que veio JSON válido antes de devolver
    return texto;
  }

  return { gerar };
})();
