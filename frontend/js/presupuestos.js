if (!obtenerToken()) window.location.href = "index.html";

const formPresupuesto = document.getElementById("formPresupuesto");
const tablaPresupuestos = document.getElementById("tablaPresupuestos");
const mensajeErrorPr = document.getElementById("mensajeError");

document.addEventListener("DOMContentLoaded", async () => {
    await cargarCategorias();
    await cargarPresupuestos();
});
