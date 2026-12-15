if (!obtenerToken()) window.location.href = "index.html";

const formCategoria = document.getElementById("formCategoria");
const tablaCategorias = document.getElementById("tablaCategorias");
const mensajeErrorCat = document.getElementById("mensajeError");

document.addEventListener("DOMContentLoaded", cargarCategorias);
