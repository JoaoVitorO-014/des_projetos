export function getProducts() {
  const data = localStorage.getItem("products");
  return data ? JSON.parse(data) : [];
}

export function addProduct(product) {
  const products = getProducts();
  products.push(product);
  localStorage.setItem("products", JSON.stringify(products));
}

export function deleteProduct(id) {
  let products = getProducts();
  products = products.filter(p => p.id !== id);
  localStorage.setItem("products", JSON.stringify(products));
}