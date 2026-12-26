export function bindLogin(handler) {
  const form = document.getElementById("loginForm");
  form.addEventListener("submit", (event) => {
    event.preventDefault();

    handler({
      email: document.getElementById("email").value,
      password: document.getElementById("password").value
    });
  });
}

export function showLoginMessage(message) {
  document.getElementById("loginMessage").textContent = message;
}
