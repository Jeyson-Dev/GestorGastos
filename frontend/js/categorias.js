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
formCategoria.addEventListener("submit", async (e) => {
    e.preventDefault();
    mensajeErrorCat.textContent = "";

    const id = document.getElementById("categoriaId").value;
    const dto = {
        nombre: document.getElementById("nombre").value,
        activo: document.getElementById("activo").checked
    };

    try {
        if (id) {
            await apiFetch(`/Categorias/${id}`, "PUT", dto);
        } else {
            await apiFetch("/Categorias", "POST", dto);
        }
        formCategoria.reset();
        document.getElementById("categoriaId").value = "";
        document.getElementById("activo").checked = true;
        await cargarCategorias();
    } catch (error) {
        mensajeErrorCat.textContent = error.message;
    }
});

function editarCategoria(id, nombre, activo) {
    document.getElementById("categoriaId").value = id;
    document.getElementById("nombre").value = nombre;
    document.getElementById("activo").checked = activo;
}

async function eliminarCategoria(id) {
    if (!confirm("¿Eliminar esta categoría?")) return;
    try {
        await apiFetch(`/Categorias/${id}`, "DELETE");
        await cargarCategorias();
    } catch (error) {
        // Si el backend pide reasignación, se lo preguntamos al usuario
        if (error.message.includes("reasignarlos")) {
            const categorias = await apiFetch("/Categorias");
            const opciones = categorias.filter(c => c.id !== id).map(c => `${c.id}: ${c.nombre}`).join("\n");
            const destinoId = prompt(`${error.message}\n\nIngresa el ID de la categoría destino:\n${opciones}`);

            if (destinoId) {
                try {
                    await apiFetch(`/Categorias/${id}?categoriaDestinoId=${destinoId}`, "DELETE");
                    await cargarCategorias();
                } catch (err2) {
                    alert(err2.message);
                }
            }
        } else {
            alert(error.message);
        }
    }
}