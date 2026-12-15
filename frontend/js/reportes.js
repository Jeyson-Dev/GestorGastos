if (!obtenerToken()) window.location.href = "index.html";

document.addEventListener("DOMContentLoaded", () => {
    const boton = document.getElementById("consultarReporte");
    if (boton) boton.addEventListener("click", cargarReporte);
    cargarReporte();
});
