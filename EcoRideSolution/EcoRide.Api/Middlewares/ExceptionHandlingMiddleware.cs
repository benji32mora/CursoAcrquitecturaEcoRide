using Microsoft.AspNetCore.Mvc;
using FluentValidation;
using System.Text.Json;

namespace EcoRide.Api.Middlewares
{
    public class ExceptionHandlingMiddleware
    {

        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;

        public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
        { 
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception interceptada en el pipeline de Ecoride.");
                await HandleExceptionAsync(context, ex);
            }
        }

        private static Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            context.Response.ContentType = "application/problem+json";
            var problemDetails = new ProblemDetails { Instance = context.Request.Path };

            if (exception is ValidationException validationException)
            {
                context.Response.StatusCode = StatusCodes.Status400BadRequest;
                problemDetails.Status = StatusCodes.Status400BadRequest;
                problemDetails.Title = "Errrores de calidaccion en la petición.";
                problemDetails.Detail = "uno o mas campos enviados no cumple con los requisitos del negocio";

                var errors = validationException.Errors
                .GroupBy(e => e.PropertyName)
                .ToDictionary(
                    g => g.Key,
                    g => g.Select(e => e.ErrorMessage).ToArray()
                );

                problemDetails.Extensions.Add("errors", errors);
            }
            else if (exception is Shared.BusinessException)
            {
                context.Response.StatusCode = StatusCodes.Status400BadRequest;
                problemDetails.Status = StatusCodes.Status400BadRequest;
                problemDetails.Title = "Validacion de Regla de Negocio";
                problemDetails.Detail = exception.Message;

            }
            else
            {
                context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                problemDetails.Status = StatusCodes.Status500InternalServerError;
                problemDetails.Title = "Fallo General del Sistema";
                problemDetails.Detail = "Ocurrio un error inesperado. Intente mas tarde.";
            }

            var jsonResult = JsonSerializer.Serialize(problemDetails);
            return context.Response.WriteAsync(jsonResult);

        }
    }
}
