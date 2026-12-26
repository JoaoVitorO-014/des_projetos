import { getProducts } from "../models/productModel.js";
import { showWelcome, renderSummary, renderRecentProducts } from "../views/dashboardView.js";
import { requireAuth, bindLogout } from "../utils/session.js";

const user = requireAuth();
const products = getProducts();

showWelcome(user.name);
bindLogout();

const summary = {
  total: products.length,
  active: products.filter(product => product.active).length,
  average: products.length > 0 ? products.reduce((acc, product) => acc + product.price, 0) / products.length : 0
};

renderSummary(summary);
renderRecentProducts(products.slice(-3).reverse());