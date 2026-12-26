// Configuração da API do Gemini.
// ATENÇÃO: num jogo 100% front-end a chave fica visível no código. Use só localmente.
const CONFIG = {
  GEMINI_API_KEY: 'AQ.Ab8RN6K8ag52rgwqKi4aSOiFQ7ezahAKvnUlkwF3Kn4WYjYAnw',
  // tentados em ordem: se um estiver sobrecarregado (503) ou indisponível, usa o próximo
  MODELOS: ['gemini-3.5-flash-lite', 'gemini-3.5-flash', 'gemini-flash-latest', 'gemini-flash-lite-latest'],
};
