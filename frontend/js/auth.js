// Solo se ejecuta si el formulario de login existe en la página actual
const formLogin = document.getElementById("formLogin");
if (formLogin) {
    formLogin.addEventListener("submit", async (e) => {
        e.preventDefault(); // evita que la página recargue (comportamiento por defecto de un form)

        const email = document.getElementById("email").value;
        const password = document.getElementById("password").value;
        const mensajeError = document.getElementById("mensajeError");

        try {
            const resultado = await apiFetch("/Auth/login", "POST", { email, password });
            guardarToken(resultado.token);
            const nombre = resultado.nombre || resultado.usuarioNombre || resultado.user?.nombre || "Usuario";
            guardarUsuario(nombre);
            window.location.href = "dashboard.html"; // redirige al entrar
        } catch (error) {
            mensajeError.textContent = error.message;
        }
    });
}

// Solo se ejecuta si el formulario de registro existe en la página actual
const formRegistro = document.getElementById("formRegistro");
if (formRegistro) {
    formRegistro.addEventListener("submit", async (e) => {
        e.preventDefault();

        const nombre = document.getElementById("nombre").value;
        const email = document.getElementById("email").value;
        const password = document.getElementById("password").value;
        const mensajeError = document.getElementById("mensajeError");

        try {
            const resultado = await apiFetch("/Auth/registro", "POST", { nombre, email, password });
            guardarToken(resultado.token);
            guardarUsuario(nombre);
            window.location.href = "dashboard.html";
        } catch (error) {
            mensajeError.textContent = error.message;
        }
    });
}