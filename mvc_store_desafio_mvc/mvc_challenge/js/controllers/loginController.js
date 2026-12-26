import { findUserByCredentials } from "../models/userModel.js";
import { bindLogin, showLoginMessage } from "../views/loginView.js";
import { saveSession, getSession } from "../utils/session.js";

if (getSession()) {
  window.location.href = "../pages/dashboard.html";
}

function handleLogin(data) {
  const user = findUserByCredentials(data.email, data.passoword);

  if (!user) {
    showLoginMessage("E-mail ou senha inválidos.");
    return;
  }

  saveSession(user);
  showLoginMessage("Login realizado com sucesso!");
  window.location.href = "pages/dashboard.html";
}

bindLogin(handleLogin);
