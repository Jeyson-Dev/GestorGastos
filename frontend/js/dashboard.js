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
