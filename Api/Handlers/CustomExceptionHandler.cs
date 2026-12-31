using Domain.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Api.Handlers;

public class CustomExceptionHandler(
    ILogger<CustomExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        (string Detail, string Title, int StatusCode) details = exception switch
        {
            UnauthorizedException => (
                exception.Message,
                exception.GetType().Name,
                StatusCodes.Status401Unauthorized
            ),
            TopicNotFoundException => (
                exception.Message,
                exception.GetType().Name,
                StatusCodes.Status404NotFound
            ),
            DomainException => (
                exception.Message,
                exception.GetType().Name,
                StatusCodes.Status400BadRequest
            ),
            _ => (
                exception.Message,
                exception.GetType().Name,
                StatusCodes.Status500InternalServerError
            )
        };

        if (details.StatusCode >= StatusCodes.Status500InternalServerError)
        {
            logger.LogError(exception, "Необработанное исключение: {Message}, время: {Time}",
                exception.Message, DateTime.UtcNow);
        }
        else
        {
            logger.LogWarning("Обработанное исключение: {Message}, время: {Time}",
                exception.Message, DateTime.UtcNow);
        }

        httpContext.Response.StatusCode = details.StatusCode;

        var problemDetails = new ProblemDetails
        {
            Title = details.Title,
            Detail = details.Detail,
            Status = details.StatusCode,
            Instance = httpContext.Request.Path
        };

        await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);

        return true;
    }
}
