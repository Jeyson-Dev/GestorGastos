// Protege la página: si no hay token, regresa al login
if (!obtenerToken()) window.location.href = "index.html";

const formGasto = document.getElementById("formGasto");
const tablaGastos = document.getElementById("tablaGastos");
const mensajeError = document.getElementById("mensajeError");

async function cargarNombreUsuario() {
    const elemento = document.getElementById("bienvenidaUsuario");
    if (!elemento) return;

    const nombreGuardado = obtenerUsuario();
    if (nombreGuardado && nombreGuardado !== "Usuario") {
        elemento.textContent = `Bienvenido/a, ${nombreGuardado}`;
        return;
    }

    try {
        const perfil = await apiFetch("/Usuarios/perfil");
        const nombre = perfil?.nombre || "Usuario";
        guardarUsuario(nombre);
        elemento.textContent = `Bienvenido/a, ${nombre}`;
    } catch (error) {
        elemento.textContent = "Bienvenido/a";
    }
}

// Carga inicial: categorías, métodos de pago y gastos existentes
document.addEventListener("DOMContentLoaded", async () => {
    try {
        await cargarNombreUsuario();
        await cargarCategorias();
        await cargarMetodosPago();
        await cargarGastos();
    } catch (error) {
        console.error("Error en carga inicial:", error);
        mensajeError.textContent = "Error al cargar datos iniciales";
    }
});

async function cargarCategorias() {
    try {
        const categorias = await apiFetch("/Categorias");
        const select = document.getElementById("categoriaId");
        select.innerHTML = categorias.filter(c => c.activo)
            .map(c => `<option value="${c.id}">${c.nombre}</option>`).join("");

        // También llena el select del filtro
        const filtro = document.getElementById("filtroCategoria");
        filtro.innerHTML = `<option value="">Todas</option>` +
            categorias.map(c => `<option value="${c.id}">${c.nombre}</option>`).join("");
    } catch (error) {
        console.error("Error cargando categorías:", error);
    }
}

async function cargarMetodosPago() {
    try {
        const select = document.getElementById("metodoPagoId");
        const metodos = await apiFetch("/MetodosPago");
        select.innerHTML = metodos
            .map(m => `<option value="${m.id}">${m.nombre}</option>`)
            .join("");
    } catch (error) {
        console.error("Error cargando métodos de pago:", error);
    }
}

async function cargarGastos() {
    try {
        const categoriaId = document.getElementById("filtroCategoria").value;
        const desde = document.getElementById("filtroDesde").value;
        const hasta = document.getElementById("filtroHasta").value;

        const params = new URLSearchParams();
        if (categoriaId) params.append("categoriaId", categoriaId);
        if (desde) params.append("desde", desde);
        if (hasta) params.append("hasta", hasta);

        const gastos = await apiFetch(`/Gastos?${params.toString()}`);
        console.log("Gastos cargados:", gastos);

        if (!gastos || gastos.length === 0) {
            tablaGastos.innerHTML = `<tr><td colspan="6" style="text-align:center; padding: 20px; color: #59718f;">No hay gastos registrados</td></tr>`;
            return;
        }

        tablaGastos.innerHTML = gastos.map(g => `
    <tr>
      <td>${new Date(g.fecha).toLocaleDateString('es-ES')}</td>
      <td>${g.categoriaNombre || 'Sin categoría'}</td>
      <td>${g.metodoPagoNombre || 'Sin método'}</td>
      <td>$${parseFloat(g.monto).toFixed(2)}</td>
      <td>${g.descripcion || '-'}</td>
      <td>
        <button class="btn-secundario" onclick="editarGasto(${g.id}, ${g.monto}, '${g.fecha.split("T")[0]}', ${g.categoriaId}, ${g.metodoPagoId}, '${(g.descripcion || "").replace(/'/g, "\\'")}')">Editar</button>
        <button class="btn-peligro" onclick="eliminarGasto(${g.id})">Eliminar</button>
      </td>
    </tr>
  `).join("");
    } catch (error) {
        console.error("Error cargando gastos:", error);
        mensajeError.textContent = "Error al cargar gastos: " + error.message;
    }
}

// Crear o actualizar (el mismo form sirve para ambos casos)
formGasto.addEventListener("submit", async (e) => {
    e.preventDefault();
    mensajeError.textContent = "";

    const id = document.getElementById("gastoId").value;
    const dto = {
        monto: parseFloat(document.getElementById("monto").value),
        fecha: document.getElementById("fecha").value,
        categoriaId: parseInt(document.getElementById("categoriaId").value),
        metodoPagoId: parseInt(document.getElementById("metodoPagoId").value),
        descripcion: document.getElementById("descripcion").value || null
    };

    try {
        console.log("Guardando gasto:", dto);
        if (id) {
            await apiFetch(`/Gastos/${id}`, "PUT", dto);
            mensajeError.textContent = "✓ Gasto actualizado correctamente";
            mensajeError.className = "exito";
        } else {
            await apiFetch("/Gastos", "POST", dto);
            mensajeError.textContent = "✓ Gasto guardado correctamente";
            mensajeError.className = "exito";
        }
        setTimeout(() => {
            mensajeError.textContent = "";
            mensajeError.className = "error";
        }, 3000);
        
        formGasto.reset();
        document.getElementById("gastoId").value = "";
        await cargarGastos();
    } catch (error) {
        console.error("Error guardando gasto:", error);
        mensajeError.textContent = "❌ Error: " + error.message;
        mensajeError.className = "error";
    }
});

function editarGasto(id, monto, fecha, categoriaId, metodoPagoId, descripcion) {
    document.getElementById("gastoId").value = id;
    document.getElementById("monto").value = monto;
    document.getElementById("fecha").value = fecha;
    document.getElementById("categoriaId").value = categoriaId;
    document.getElementById("metodoPagoId").value = metodoPagoId;
    document.getElementById("descripcion").value = descripcion;
    window.scrollTo(0, 0); // sube al formulario para que el usuario vea qué está editando
}

async function eliminarGasto(id) {
    if (!confirm("¿Seguro que quieres eliminar este gasto?")) return;
    try {
        await apiFetch(`/Gastos/${id}`, "DELETE");
        await cargarGastos();
    } catch (error) {
        alert(error.message);
    }
}

// ---------- Exportaciones ----------
function descargarExcel() { apiDescargarArchivo("/Exportaciones/excel", "gastos.xlsx"); }
function descargarTxt() { apiDescargarArchivo("/Exportaciones/txt", "gastos.txt"); }
function descargarJson() { apiDescargarArchivo("/Exportaciones/json", "gastos.json"); }

// ---------- Importación ----------
async function importarExcel() {
    const input = document.getElementById("archivoExcel");
    const resultadoDiv = document.getElementById("resultadoImportacion");

    if (!input.files.length) {
        alert("Selecciona un archivo primero");
        return;
    }

    const formData = new FormData();
    formData.append("archivo", input.files[0]);

    try {
        const token = obtenerToken();
        const respuesta = await fetch(`${API_URL}/Importacion/excel`, {
            method: "POST",
            headers: { Authorization: `Bearer ${token}` }, // OJO: sin Content-Type, el navegador lo arma solo con el boundary correcto
            body: formData
        });

        const resultado = await respuesta.json();

        resultadoDiv.innerHTML = `
        <p>Total: ${resultado.totalFilas} | Exitosas: ${resultado.filasExitosas} | Con error: ${resultado.filasConError}</p>
        <ul>
        ${resultado.detalle
                .filter(f => !f.esValida)
                .map(f => `<li class="error">Fila ${f.numeroFila}: ${f.error}</li>`)
                .join("")}
      </ul>
    `;

        await cargarGastos(); // refresca la tabla con los nuevos gastos importados
    } catch (error) {
        resultadoDiv.innerHTML = `<p class="error">${error.message}</p>`;
    }
}