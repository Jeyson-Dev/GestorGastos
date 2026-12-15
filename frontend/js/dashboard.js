// Protege la página: si no hay token, regresa al login
if (!obtenerToken()) window.location.href = "index.html";

const formGasto = document.getElementById("formGasto");
const tablaGastos = document.getElementById("tablaGastos");
const mensajeError = document.getElementById("mensajeError");
