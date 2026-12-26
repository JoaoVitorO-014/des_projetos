export function renderProductsTable(products) {
  const tbody = document.getElementById("productsTableBody");
  if (!tbody) return;
  tbody.innerHTML = "";

  products.forEach(product => {
    const tr = document.createElement("tr");
    tr.innerHTML = `
      <td>${product.id}</td>
      <td><strong>${product.name}</strong></td>
      <td>${product.category}</td>
      <td>R$ ${Number(product.price).toFixed(2)}</td>
      <td>
        <span class="status-badge ${product.active ? 'active' : 'inactive'}">
          ${product.active ? 'Disponível' : 'Esgotado'}
        </span>
      </td>
      <td>
        <button class="btn-delete danger" data-id="${product.id}">Remover</button>
      </td>
    `;
    tbody.appendChild(tr);
  });
}

export function bindSearch(handler) {
  document.getElementById("searchInput")?.addEventListener("input", (e) => handler(e.target.value));
}

export function bindFilters(handler) {
  document.getElementById("categoryFilter")?.addEventListener("change", (e) => handler(e.target.value));
}