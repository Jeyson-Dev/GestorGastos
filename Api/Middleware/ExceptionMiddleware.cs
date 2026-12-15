using Application.DTOs;
using Application.Exceptions;
using System.Net;
using System.Text.Json;

namespace Api.Middleware
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;

        public ExceptionMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context); // deja pasar el request normalmente
            }
            catch (Exception ex)
            {
                await ManejarExcepcionAsync(context, ex);
            }
        }

        private static Task ManejarExcepcionAsync(HttpContext context, Exception ex)
        {
            context.Response.ContentType = "application/json";

            // Cada tipo de excepción se traduce a un código HTTP distinto
            var statusCode = ex switch
            {
                NotFoundException => HttpStatusCode.NotFound,        // 404
                ValidationException => HttpStatusCode.BadRequest,    // 400
                BusinessRuleException => HttpStatusCode.Conflict,    // 409
                _ => HttpStatusCode.InternalServerError              // 500 para lo no previsto
            };

            context.Response.StatusCode = (int)statusCode;

            var respuesta = new ErrorResponseDto
            {
                Mensaje = ex.Message,
                Detalle = statusCode == HttpStatusCode.InternalServerError ? null : ex.GetType().Name
            };

            var opciones = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
            return context.Response.WriteAsync(JsonSerializer.Serialize(respuesta, opciones));
        }
    }
}
