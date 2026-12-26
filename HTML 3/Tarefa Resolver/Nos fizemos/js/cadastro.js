document.getElementById('cadastroForm').addEventListener('submit', (e) => {
  e.preventDefault();

  const nome = document.getElementById('nome').value.trim();
  const email = document.getElementById('email').value.trim();
  const password = document.getElementById('password').value;
  const confirmPassword = document.getElementById('confirmPassword').value;

  if (!nome || !email || !password || !confirmPassword) {
    alert('Preencha todos os campos!');
    return;
  }

  if (password !== confirmPassword) {
    alert('As senhas não coincidem!');
    return;
  }

  let usuarios = JSON.parse(localStorage.getItem('usuarios')) || [];

  const existe = usuarios.find(user => user.email === email);
  if (existe) {
    alert('E-mail já cadastrado!');
    return;
  }

  usuarios.push({ nome, email, password });

  localStorage.setItem('usuarios', JSON.stringify(usuarios));

  alert('Cadastro realizado com sucesso!');

  // ✅ REDIRECIONAMENTO CERTO
  window.location.href = 'index.html';
});