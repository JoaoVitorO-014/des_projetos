document.getElementById('loginForm').addEventListener('submit', (e) => {
  e.preventDefault();

  const email = document.getElementById('email').value.trim();
  const password = document.getElementById('password').value;

  let usuarios = JSON.parse(localStorage.getItem('usuarios')) || [];

  const usuario = usuarios.find(
    user => user.email === email && user.password === password
  );

  if (usuario) {
    sessionStorage.setItem('usuarioLogado', JSON.stringify(usuario));
    alert('Login realizado!');
    window.location.href = '../Pages/dashboard.html'; // se tiver
  } else {
    alert('E-mail ou senha inválidos!');
  }
});