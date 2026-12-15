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

formPresupuesto.addEventListener("submit", async (e) => {
    e.preventDefault();
    mensajeErrorPr.textContent = "";

    const dto = {
        categoriaId: parseInt(document.getElementById("categoriaId").value),
        mes: parseInt(document.getElementById("mes").value),
        anio: parseInt(document.getElementById("anio").value),
        montoLimite: parseFloat(document.getElementById("montoLimite").value)
    };

    try {
        await apiFetch("/Presupuestos", "POST", dto);
        formPresupuesto.reset();
        await cargarPresupuestos();
    } catch (error) {
        mensajeErrorPr.textContent = error.message;
    }
});

async function eliminarPresupuesto(id) {
    if (!confirm("¿Eliminar este presupuesto?")) return;
    try {
        await apiFetch(`/Presupuestos/${id}`, "DELETE");
        await cargarPresupuestos();
    } catch (error) {
        alert(error.message);
    }
}
