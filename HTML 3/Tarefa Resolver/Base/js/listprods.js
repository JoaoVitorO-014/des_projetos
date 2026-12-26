document.addEventListener('DOMContentLoaded', () => {
    const listaCorpo = document.getElementById('listaCorpo');
    const mensagemVazia = document.getElementById('mensagemVazia');

    // Busca os produtos salvos no localStorage (converte de String para Objeto)
    const produtos = JSON.parse(localStorage.getItem('meusProdutos')) || [];

    if (produtos.length === 0) {
        mensagemVazia.style.display = 'block';
    } else {
        produtos.forEach(produto => {
            const linha = document.createElement('tr');

            // Formata o preço para Real R$
            const precoFormatado = parseFloat(produto.preco).toLocaleString('pt-br', {
                style: 'currency',
                currency: 'BRL'
            });

            linha.innerHTML = `
                <td>${produto.nome}</td>
                <td>${produto.categoria}</td>
                <td>${precoFormatado}</td>
                <td>${produto.estoque}</td>
                <td>
                    <span class="status-badge ${produto.ativo ? 'status-ativo' : 'status-inativo'}">
                        ${produto.ativo ? 'Ativo' : 'Inativo'}
                    </span>
                </td>
            `;

            listaCorpo.appendChild(linha);
        });
    }
});