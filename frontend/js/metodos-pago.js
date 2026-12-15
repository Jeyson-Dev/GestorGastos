if (!obtenerToken()) window.location.href = "index.html";

const formMetodo = document.getElementById("formMetodo");
const tablaMetodos = document.getElementById("tablaMetodos");
const mensajeErrorMp = document.getElementById("mensajeError");

document.addEventListener("DOMContentLoaded", cargarMetodos);

async function cargarMetodos() {
  const metodos = await apiFetch("/MetodosPago");
  tablaMetodos.innerHTML = metodos.map(m => `
    <tr>
      <td>${m.icono ?? ""}</td>
      <td>${m.nombre}</td>
      <td>
        <button class="btn-secundario" onclick="editarMetodo(${m.id}, '${m.nombre}', '${m.icono ?? ""}')">Editar</button>
        <button class="btn-peligro" onclick="eliminarMetodo(${m.id})">Eliminar</button>
      </td>
    </tr>
  `).join("");
}
