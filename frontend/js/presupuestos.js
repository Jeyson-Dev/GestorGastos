if (!obtenerToken()) window.location.href = "index.html";

const formPresupuesto = document.getElementById("formPresupuesto");
const tablaPresupuestos = document.getElementById("tablaPresupuestos");
const mensajeErrorPr = document.getElementById("mensajeError");

document.addEventListener("DOMContentLoaded", async () => {
    await cargarCategorias();
    await cargarPresupuestos();
});

async function cargarCategorias() {
    const select = document.getElementById("categoriaId");
    const categorias = await apiFetch("/Categorias");
    select.innerHTML = categorias.map(c => `<option value="${c.id}">${c.nombre}</option>`).join("");
}
