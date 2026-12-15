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

// Función central: TODAS las llamadas al backend pasan por aquí.
// Arma la URL, agrega el header Authorization automáticamente si hay token,
// y maneja errores de forma consistente.
async function apiFetch(endpoint, metodo = "GET", body = null) {
    const headers = { "Content-Type": "application/json" };

    const token = obtenerToken();
    if (token) {
        headers["Authorization"] = `Bearer ${token}`;
    }

    const opciones = { method: metodo, headers };
    if (body) {
        opciones.body = JSON.stringify(body);
    }

    const respuesta = await fetch(`${API_URL}${endpoint}`, opciones);

    // Si el token venció o es inválido, mandamos al login directamente
    if (respuesta.status === 401) {
        cerrarSesion();
        throw new Error("Sesión expirada, inicia sesión de nuevo");
    }

    // Respuestas sin contenido (204 No Content) no traen JSON que parsear
    if (respuesta.status === 204) {
        return null;
    }

    const datos = await respuesta.json().catch(() => null);

    if (!respuesta.ok) {
        // El backend siempre responde errores con { mensaje, detalle } (ErrorResponseDto)
        const mensaje = datos?.mensaje || "Ocurrió un error inesperado";
        throw new Error(mensaje);
    }

    return datos;
}

// Para descargas de archivos (Excel, TXT) que no son JSON
async function apiDescargarArchivo(endpoint, nombreArchivo) {
    const token = obtenerToken();
    const respuesta = await fetch(`${API_URL}${endpoint}`, {
        headers: { Authorization: `Bearer ${token}` }
    });

    if (!respuesta.ok) throw new Error("No se pudo descargar el archivo");

    const blob = await respuesta.blob();
    const url = window.URL.createObjectURL(blob);
    const link = document.createElement("a");
    link.href = url;
    link.download = nombreArchivo;
    link.click();
    window.URL.revokeObjectURL(url);
}