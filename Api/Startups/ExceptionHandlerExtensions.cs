using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Diagnostics;

namespace Api.Startups;

public static class ExceptionHandlerExtensions
{
    public static WebApplicationBuilder ConfigExceptionHandler(this WebApplicationBuilder builder)
    {
        builder.Services.AddExceptionHandler(options => options.ExceptionHandler = async context =>
        {
            // Establecer código de estado HTTP
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
            context.Response.ContentType = "application/json";

            // Obtener detalles del error
            IExceptionHandlerFeature? exceptionFeature = context.Features.Get<IExceptionHandlerFeature>();
            Exception? exception = exceptionFeature?.Error;

            // Crear una respuesta JSON amigable
            var response = new
            {
                success = false,
                message = "Ha ocurrido un error inesperado.",
                detail = exception?.Message, // Puedes omitir este campo en prod
                stackTrace = exception?.StackTrace // Solo para debug o logs
            };

            // Serializar y escribir la respuesta
            string json = JsonSerializer.Serialize(response);
            await context.Response.WriteAsync(json);
        });

        return builder;
    }
}
