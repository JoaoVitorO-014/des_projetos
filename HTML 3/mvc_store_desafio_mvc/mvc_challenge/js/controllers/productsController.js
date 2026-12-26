import { getProducts, deleteProduct } from "../models/productModel.js";
import { renderProductsTable, bindSearch, bindFilters } from "../views/productsView.js";
import { requireAuth, bindLogout } from "../utils/session.js";

requireAuth();
bindLogout();

function init() {
  const loadAndRender = () => {
    const products = getProducts();
    renderProductsTable(products);
  };

  // Carregamento inicial
  loadAndRender();

  bindSearch((query) => {
    const filtered = getProducts().filter(p => 
      p.name.toLowerCase().includes(query.toLowerCase())
    );
    renderProductsTable(filtered);
  });

  bindFilters((category) => {
    const all = getProducts();
    const filtered = category === "all" ? all : all.filter(p => p.category === category);
    renderProductsTable(filtered);
  });

  // Delegar clique de exclusão
  document.getElementById("productsTableBody")?.addEventListener("click", (e) => {
    if (e.target.classList.contains("btn-delete")) {
      const id = Number(e.target.dataset.id);
      deleteProduct(id);
      loadAndRender();
    }
  });
}

init();