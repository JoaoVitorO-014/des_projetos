let cliques = 0;

const btn = document.querySelector("#btn");
const resultado = document.querySelector("#resultado");



btn.addEventListener("click", function() {
    cliques++;
    resultado.textContent = "voce clicou: " + cliques;
});

reset.addEventListener("click", function() {
    cliques = 0;
    resultado.textContent = "voce clicou: " + cliques;
});

