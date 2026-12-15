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

formPassword.addEventListener("submit", async (e) => {
    e.preventDefault();
    const errorEl = document.getElementById("mensajeErrorPassword");
    const exitoEl = document.getElementById("mensajeExitoPassword");
    errorEl.textContent = "";
    exitoEl.textContent = "";

    try {
        await apiFetch("/Usuarios/password", "PUT", {
            passwordActual: document.getElementById("passwordActual").value,
            passwordNueva: document.getElementById("passwordNueva").value
        });
        exitoEl.textContent = "Contraseña actualizada correctamente";
        formPassword.reset();
    } catch (error) {
        errorEl.textContent = error.message;
    }
});