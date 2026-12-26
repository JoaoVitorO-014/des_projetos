export function showWelcome(name) {
  document.getElementById("welcomeText").textContent = `Bem-vindo(a), ${name}!`;
}

export function renderSummary(summary) {
  document.getElementById("totalProducts").textContent = summary.total;
  document.getElementById("activeProducts").textContent = summary.active;
  document.getElementById("averagePrice").textContent = `R$ ${summary.average.toFixed(2).replace('.', ',')}`;
}

export function renderRecentProducts(products) {
  const list = document.getElementById("recentProducts");
  list.innerHTML = "";

  products.forEach(product => {
    const item = document.createElement("li");
    item.textContent = `${product.name} - ${product.category} - R$ ${product.price.toFixed(2)}`;
    list.appendChild(item);
  });
}
