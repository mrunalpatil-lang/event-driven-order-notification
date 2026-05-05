using Microsoft.EntityFrameworkCore;
using OrderService.Application.Exception;
using OrderService.API.Models;
namespace OrderService.API.Middleware;

public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionMiddleware> _logger;

    public ExceptionMiddleware(
        RequestDelegate next,
        ILogger<ExceptionMiddleware> logger)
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
        catch (NotFoundException ex)
        {
            context.Response.StatusCode = StatusCodes.Status404NotFound;

            await WriteResponseAsync(context, ex.Message);
        }
        catch (ArgumentException ex)
        {
            context.Response.StatusCode = StatusCodes.Status400BadRequest;

            await context.Response.WriteAsJsonAsync(
                ApiResponse<object>.Fail(
                    "Validation failed",
                    ex.Message));
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Database update failure");

            context.Response.StatusCode = StatusCodes.Status500InternalServerError;

            await WriteResponseAsync(
                context,
                "Database operation failed",
                ex.Message);
        }
        catch (System.Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception");

            context.Response.StatusCode = StatusCodes.Status500InternalServerError;

            await WriteResponseAsync(
                context,
                "Unexpected error occurred",
                ex.Message);
        }
    }

    private static async Task WriteResponseAsync(
        HttpContext context,
        string message,
        object? errors = null)
    {
        context.Response.ContentType = "application/json";

        await context.Response.WriteAsJsonAsync(
            ApiResponse<object>.Fail(message, errors));
    }
}