document.getElementById('trocarSenhaForm').addEventListener('submit', (e) => {
  e.preventDefault();

  const email = document.getElementById('email').value.trim();
  const novaSenha = document.getElementById('novaSenha').value;
  const confirmSenha = document.getElementById('confirmSenha').value;

  if (!email || !novaSenha || !confirmSenha) {
    alert('Preencha todos os campos!');
    return;
  }

  if (novaSenha !== confirmSenha) {
    alert('As senhas não coincidem!');
    return;
  }

  let usuarios = JSON.parse(localStorage.getItem('usuarios')) || [];

  const usuarioIndex = usuarios.findIndex(user => user.email === email);

  if (usuarioIndex === -1) {
    alert('Usuário não encontrado!');
    return;
  }


  usuarios[usuarioIndex].password = novaSenha;

  localStorage.setItem('usuarios', JSON.stringify(usuarios));

  alert('Senha alterada com sucesso!');

  window.location.href = 'index.html';
});