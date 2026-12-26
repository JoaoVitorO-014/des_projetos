import { addProduct, getProducts } from "../models/productModel.js";
import { bindProductForm, showFormMessage, clearForm } from "../views/productFormView.js";
import { requireAuth, bindLogout } from "../utils/session.js";

requireAuth();
bindLogout();

function handleCreateProduct(data) {
  if (!data.name || !data.category || !data.price || !data.stock) {
    showFormMessage("Preencha todos os campos do salgado.");
    return;
  }

  const products = getProducts();
  const newProduct = {
    id: products.length,
    name: data.name,
    category: data.category,
    price: data.price,
    stock: Number(data.stock),
    active: data.active
  };

  addProduct(newProduct);
  clearForm();
  showFormMessage("Salgado adicionado ao cardápio com sucesso!");
}

bindProductForm(handleCreateProduct);