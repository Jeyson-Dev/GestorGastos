if (!obtenerToken()) window.location.href = "index.html";

const formNombre = document.getElementById("formNombre");
const formPassword = document.getElementById("formPassword");

formNombre.addEventListener("submit", async (e) => {
    e.preventDefault();
    const errorEl = document.getElementById("mensajeErrorNombre");
    const exitoEl = document.getElementById("mensajeExitoNombre");
    errorEl.textContent = "";
    exitoEl.textContent = "";

    try {
        const nombre = document.getElementById("nombre").value;
        await apiFetch("/Usuarios/perfil", "PUT", {
            nombre
        });
        guardarUsuario(nombre);
        exitoEl.textContent = "Nombre actualizado correctamente";
    } catch (error) {
        errorEl.textContent = error.message;
    }
});
