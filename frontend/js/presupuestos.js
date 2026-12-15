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

async function cargarPresupuestos() {
    const presupuestos = await apiFetch("/Presupuestos");
    tablaPresupuestos.innerHTML = presupuestos.map(p => `
    <tr>
      <td>${p.categoriaNombre}</td>
      <td>${p.mes}/${p.anio}</td>
      <td>$${p.montoLimite.toFixed(2)}</td>
      <td>$${p.gastoActual.toFixed(2)}</td>
      <td class="porcentaje-consumido">${p.porcentajeConsumido}%</td>
      <td class="alerta-celda"><span class="alerta-${p.nivelAlerta.replace('%', '')}">${p.nivelAlerta}</span></td>
      <td><button class="btn-peligro" onclick="eliminarPresupuesto(${p.id})">Eliminar</button></td>
    </tr>
  `).join("");
}
