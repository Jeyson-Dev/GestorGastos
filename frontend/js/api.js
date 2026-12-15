// URL base de tu backend — cámbiala si tu puerto es distinto
//const API_URL = "https://localhost:7095/api";
const API_URL = "http://localhost:8080/api";

// Guarda el token en localStorage después del login/registro
function guardarToken(token) {
    localStorage.setItem("token", token);
}

function obtenerToken() {
    return localStorage.getItem("token");
}

function guardarUsuario(nombre) {
    if (!nombre) return;
    localStorage.setItem("usuarioNombre", nombre);
}

function obtenerUsuario() {
    return localStorage.getItem("usuarioNombre") || "Usuario";
}

function cerrarSesion() {
    localStorage.removeItem("token");
    localStorage.removeItem("usuarioNombre");
    window.location.href = "index.html";
}
