const SESSION_KEY = "mvc_store_session";

export function saveSession(user) {
  localStorage.setItem(SESSION_KEY, JSON.stringify(user));
}

export function getSession() {
  const session = localStorage.getItem(SESSION_KEY);
  return session ? JSON.parse(session) : null;
}

export function clearSession() {
  localStorage.removeItem(SESSION_KEY);
}

export function requireAuth() {
  const user = getSession();
  if (!user) {
    window.location.href = "index.html";
  }
  return user;
}

export function bindLogout() {
  const logoutButton = document.getElementById("logoutButton");
  if (!logoutButton) return;

  logoutButton.addEventListener("click", () => {
    clearSession();
    window.location.href = "index/index.html";
  });
}
