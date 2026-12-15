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
