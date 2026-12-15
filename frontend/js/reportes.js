if (!obtenerToken()) window.location.href = "index.html";

document.addEventListener("DOMContentLoaded", () => {
    const boton = document.getElementById("consultarReporte");
    if (boton) boton.addEventListener("click", cargarReporte);
    cargarReporte();
});

async function cargarReporte() {
    const mesInput = document.getElementById("mes");
    const anioInput = document.getElementById("anio");
    const div = document.getElementById("resultadoReporte");

    if (!mesInput || !anioInput || !div) return;

    try {
        const mes = mesInput.value;
        const anio = anioInput.value;
        const reporte = await apiFetch(`/Reportes/mensual?mes=${mes}&anio=${anio}`);

        div.innerHTML = `
            <div class="report-summary">
                <div class="metric-card metric-primary">
                    <span>Total gastado</span>
                    <strong>$${(reporte.totalGastado ?? 0).toFixed(2)}</strong>
                </div>
                <div class="metric-card">
                    <span>Mes anterior</span>
                    <strong>$${(reporte.totalMesAnterior ?? 0).toFixed(2)}</strong>
                </div>
                <div class="metric-card">
                    <span>Diferencia</span>
                    <strong>${(reporte.diferenciaPorcentual ?? 0)}%</strong>
                </div>
            </div>

            <div class="report-content-grid">
                <div class="report-list-card">
                    <h3>Top categorías</h3>
                    <ul class="category-list">
                        ${(reporte.topCategorias?.length ? reporte.topCategorias : ["Sin datos"]).map((categoria, indice) => `
                            <li>
                                <span class="bullet" style="background:${["#5aa9ff", "#7ec9b4", "#ffb86c", "#c7a0ff"][indice % 4]}"></span>
                                <span>${categoria}</span>
                            </li>
                        `).join("")}
                    </ul>
                </div>

                <div class="report-chart-card">
                    <h3>Desglose mensual</h3>
                    <canvas id="chartMensual" height="220"></canvas>
                </div>
            </div>

            <div class="table-wrap report-table-wrap">
                <table class="report-table">
                    <thead>
                        <tr>
                            <th>Categoría</th>
                            <th>Total</th>
                            <th>%</th>
                        </tr>
                    </thead>
                    <tbody>
                        ${reporte.desglosePorCategoria?.map(d => `
                            <tr>
                                <td>${d.categoriaNombre}</td>
                                <td>$${(d.total ?? 0).toFixed(2)}</td>
                                <td>${d.porcentaje ?? 0}%</td>
                            </tr>
                        `).join("") || "<tr><td colspan='3'>Sin datos para este período</td></tr>"}
                    </tbody>
                </table>
            </div>
        `;

        const canvas = document.getElementById("chartMensual");
        if (canvas && reporte.desglosePorCategoria?.length) {
            dibujarGraficaPastel(canvas, reporte.desglosePorCategoria);
        }
    } catch (error) {
        div.innerHTML = `<p class="error">${error.message}</p>`;
    }
}
