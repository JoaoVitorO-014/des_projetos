document.addEventListener('DOMContentLoaded', () => {
    const form = document.getElementById('formSalgado');
    const mensagemStatus = document.getElementById('mensagemStatus');
    const btnCadastrar = document.getElementById('btnCadastrar');

    const atualizarStatus = (mensagem, tipo = 'default') => {
        mensagemStatus.textContent = mensagem;
        mensagemStatus.classList.remove('success', 'error');

        if (tipo === 'success') {
            mensagemStatus.classList.add('success');
        } else if (tipo === 'error') {
            mensagemStatus.classList.add('error');
        }
    };

    form.addEventListener('submit', function(event) {
        event.preventDefault();

        btnCadastrar.textContent = 'Salvando...';
        btnCadastrar.disabled = true;

        const nome = document.getElementById('nome').value.trim();
        const categoria = document.getElementById('categoria').value;
        const preco = document.getElementById('preco').value;
        const estoque = document.getElementById('estoque').value;
        const ativo = document.getElementById('ativo').checked;

        if (!nome || !categoria || !preco || !estoque) {
            atualizarStatus('⚠️ Erro: Preencha todos os campos.', 'error');
            resetarBotao();
            return;
        }

        // Criar o objeto corretamente
        const produtoParaSalvar = {
            id: Date.now(),
            nome: nome,
            categoria: categoria,
            preco: preco,
            estoque: estoque,
            ativo: ativo
        };

        setTimeout(() => {
            try {
                // Pega a lista existente
                const dadosLocais = localStorage.getItem('meusProdutos');
                const listaAtual = dadosLocais ? JSON.parse(dadosLocais) : [];
                
                // Adiciona o novo produto
                listaAtual.push(produtoParaSalvar);
                
                // Salva a lista atualizada
                localStorage.setItem('meusProdutos', JSON.stringify(listaAtual));

                atualizarStatus(`✅ Sucesso! '${nome}' foi cadastrado.`, 'success');
                form.reset();
                
            } catch (error) {
                console.error(error); // Isso ajuda a ver o erro real no F12 do navegador
                atualizarStatus('❌ Erro técnico ao salvar.', 'error');
            }

            resetarBotao();
        }, 800); 
    });

    function resetarBotao() {
        btnCadastrar.textContent = 'Salvar produto';
        btnCadastrar.disabled = false;
    }
});