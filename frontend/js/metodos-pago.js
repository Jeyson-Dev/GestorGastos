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

formMetodo.addEventListener("submit", async (e) => {
    e.preventDefault();
    mensajeErrorMp.textContent = "";

    const id = document.getElementById("metodoId").value;
    const dto = {
        nombre: document.getElementById("nombre").value,
        icono: document.getElementById("icono").value || null
    };

    try {
        if (id) {
            await apiFetch(`/MetodosPago/${id}`, "PUT", dto);
        } else {
            await apiFetch("/MetodosPago", "POST", dto);
        }
        formMetodo.reset();
        document.getElementById("metodoId").value = "";
        await cargarMetodos();
    } catch (error) {
        mensajeErrorMp.textContent = error.message;
    }
});

function editarMetodo(id, nombre, icono) {
    document.getElementById("metodoId").value = id;
    document.getElementById("nombre").value = nombre;
    document.getElementById("icono").value = icono;
}

async function eliminarMetodo(id) {
    if (!confirm("¿Eliminar este método de pago?")) return;
    try {
        await apiFetch(`/MetodosPago/${id}`, "DELETE");
        await cargarMetodos();
    } catch (error) {
        alert(error.message);
    }
}