export function bindProductForm(handler) {
  const form = document.getElementById("productForm");

  form.addEventListener("submit", (event) => {
    event.preventDefault();

    handler({
      name: document.getElementById("productName").value,
      category: document.getElementById("productCategory").value,
      price: document.getElementById("productPrice").value,
      stock: document.getElementById("productStock").value,
      active: document.getElementById("productActive").checked
    });
  });
}

export function showFormMessage(message) {
  document.getElementById("formMessage").textContent = message;
}

export function clearForm() {
  document.getElementById("productForm").reset();
}
