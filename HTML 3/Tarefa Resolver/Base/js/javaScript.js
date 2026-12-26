import { carregarDados, salvarDados } from '../utils/storage.js';

document.getElementById('loginForm').addEventListener('submit', (e) => {
  e.preventDefault();
  
  const email = document.getElementById('email').value;
  const password = document.getElementById('password').value;
  

  if (email === 'admin@lanchonete.com' && password === '123456') {
    sessionStorage.setItem('usuarioLogado', 'true');
    window.location.href = '../pages/dashboard.html';
  } else {
    alert('Credenciais inválidas! Use: admin@lanchonete.com / 123456');
  }
});