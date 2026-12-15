# Gestor de Gastos Personales

Aplicación web para registrar gastos, controlar presupuestos mensuales por categoría y ver en qué se
va el dinero. Tiene una API REST en ASP.NET Core y un frontend en HTML, CSS y JavaScript.

![Panel con gastos y reporte mensual](docs/capturas/dashboard.png)

## Funcionalidades

- **Cuentas:** registro e inicio de sesión con JWT y contraseñas protegidas con BCrypt. Cada usuario
  solo ve sus propios datos.
- **Gastos:** registro, edición, eliminación y filtros por categoría y fecha.
- **Presupuestos:** límite mensual por categoría, con alertas al 50%, 80% y 100%.
- **Reportes:** total del mes, desglose por categoría y comparación con el mes anterior.
- **Importación desde Excel:** valida cada fila e informa los errores sin detener las demás.
- **Exportación:** Excel, TXT y JSON.

![Presupuestos con niveles de alerta](docs/capturas/presupuestos.png)

## Tecnologías

C#, .NET 10, ASP.NET Core Web API, Entity Framework Core, SQL Server 2022, JWT, BCrypt, ClosedXML,
xUnit, Docker Compose, HTML, CSS y JavaScript.

## Arquitectura

| Proyecto | Responsabilidad |
|---|---|
| `Domain` | Entidades y sus reglas (por ejemplo, un gasto no puede tener monto negativo ni fecha futura) |
| `Application` | Servicios, DTO e interfaces. Contiene la lógica de negocio |
| `Infrastructure` | Entity Framework Core, repositorios, archivos Excel y seguridad |
| `Api` | Controladores, autenticación, manejo de errores y configuración |
| `Tests` | Pruebas unitarias con xUnit |
| `frontend` | Páginas web que consumen la API |

## Ejecutar con Docker

Requiere Docker con Compose v2 y los puertos 80, 8080 y 1433 libres.

```bash
git clone https://github.com/Jeyson-Dev/GestorGastos.git
cd GestorGastos
cp .env.example .env
```

En PowerShell, el último comando es `Copy-Item .env.example .env`. Cambie los valores de `.env` y
levante el proyecto:

```bash
docker compose up --build
```

- Aplicación: <http://localhost>
- API: <http://localhost:8080/api>

La base de datos se crea sola: la API espera a que SQL Server esté listo y aplica las migraciones.

## Ejecutar sin Docker

Requiere el SDK de .NET 10 y SQL Server.

La clave de los tokens no está en el repositorio. Configúrela una vez con user-secrets, con un mínimo
de 32 caracteres:

```bash
dotnet user-secrets set "Jwt:Key" "<su clave aleatoria>" --project Api
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "<su cadena de conexión>" --project Api
dotnet run --project Api --urls http://localhost:8080
```

Después, sirva la carpeta `frontend` con cualquier servidor estático, como Live Server de Visual
Studio Code.

## Pruebas

```bash
dotnet test
```

Usan una base de datos en memoria, así que no necesitan SQL Server ni Docker. Cubren los límites de
las alertas de presupuesto, el acceso a datos de otro usuario, los reportes y la importación.

## Formato del Excel para importar

La primera fila es el encabezado. La categoría y el método de pago deben existir en su cuenta.

| Fecha | Categoría | Método de pago | Monto | Descripción |
|---|---|---|---|---|
| 2026-03-10 | Comida | Efectivo | 250 | Almuerzo |

## Autor

Jeyson Wascar Adames Echavarria · [github.com/Jeyson-Dev](https://github.com/Jeyson-Dev)
