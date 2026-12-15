if (!obtenerToken()) window.location.href = "index.html";

const formCategoria = document.getElementById("formCategoria");
const tablaCategorias = document.getElementById("tablaCategorias");
const mensajeErrorCat = document.getElementById("mensajeError");

document.addEventListener("DOMContentLoaded", cargarCategorias);

async function cargarCategorias() {
    const categorias = await apiFetch("/Categorias");
    tablaCategorias.innerHTML = categorias.map(c => `
    <tr>
      <td>${c.nombre}</td>
      <td>${c.activo ? "Activa" : "Inactiva"}</td>
      <td>
        <button class="btn-secundario" onclick="editarCategoria(${c.id}, '${c.nombre}', ${c.activo})">Editar</button>
        <button class="btn-peligro" onclick="eliminarCategoria(${c.id})">Eliminar</button>
      </td>
    </tr>
  `).join("");
}
