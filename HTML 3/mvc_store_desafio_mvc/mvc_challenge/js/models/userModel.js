export const users = [
  { id: 1, name: "Administrador", email: "admin@loja.com", password: "123456", role: "admin" },
  { id: 2, name: "Operador", email: "user@loja.com", password: "654321", role: "user" }
];

export function findUserByCredentials(email, password) {
  return users.find(user => user.email === email && user.password === password);
}
