if (!obtenerToken()) window.location.href = "index.html";

const formMetodo = document.getElementById("formMetodo");
const tablaMetodos = document.getElementById("tablaMetodos");
const mensajeErrorMp = document.getElementById("mensajeError");

document.addEventListener("DOMContentLoaded", cargarMetodos);
