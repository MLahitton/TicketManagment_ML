using System.Net;
using System.Text.Json;
using AirlineTicketSystem.Domain.Exceptions;
using FluentValidation;
namespace AirlineTicketSystem.Api.Middlewares;
public sealed class ExceptionHandlingMiddleware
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
        catch (ValidationException validationException)
        {
            _logger.LogWarning(validationException, "Validation error detected.");
            await WriteValidationResponseAsync(context, validationException);
        }
        catch (EntityNotFoundException notFoundException)
        {
            _logger.LogWarning(notFoundException, "Entity not found.");
            await WriteErrorResponseAsync(context, HttpStatusCode.NotFound, "Not found", notFoundException.Message);
        }
        catch (DuplicateEntityException duplicateException)
        {
            _logger.LogWarning(duplicateException, "Duplicate entity detected.");
            await WriteErrorResponseAsync(context, HttpStatusCode.Conflict, "Conflict", duplicateException.Message);
        }
        catch (DomainException domainException)
        {
            _logger.LogWarning(domainException, "Domain error detected.");
            await WriteErrorResponseAsync(context, HttpStatusCode.BadRequest, "Domain error", domainException.Message);
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Unexpected exception.");
            await WriteErrorResponseAsync(context, HttpStatusCode.InternalServerError, "Internal server error", "An unexpected error occurred.");
        }
    }
    private static Task WriteValidationResponseAsync(HttpContext context, ValidationException validationException)
    {
        context.Response.StatusCode = StatusCodes.Status400BadRequest;
        context.Response.ContentType = "application/json";
        var errors = validationException.Errors
            .GroupBy(e => e.PropertyName)
            .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).Distinct().ToArray());
        var payload = new
        {
            title = "Validation error",
            status = StatusCodes.Status400BadRequest,
            errors
        };
        return context.Response.WriteAsync(JsonSerializer.Serialize(payload));
    }
    private static Task WriteErrorResponseAsync(HttpContext context, HttpStatusCode statusCode, string title, string detail)
    {
        context.Response.StatusCode = (int)statusCode;
        context.Response.ContentType = "application/json";
        var payload = new
        {
            title,
            status = (int)statusCode,
            detail
        };
        return context.Response.WriteAsync(JsonSerializer.Serialize(payload));
    }
}