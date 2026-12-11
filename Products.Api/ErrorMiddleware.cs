using FluentValidation;

namespace Products.Api;

public class ErrorMiddleware(RequestDelegate next, ILogger<ErrorMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (ValidationException error) when (!context.Response.HasStarted)
        {
            var errors = error.Errors
                .GroupBy(item => item.PropertyName)
                .ToDictionary(group => group.Key, group => group.Select(item => item.ErrorMessage).ToArray());

            await Results.ValidationProblem(errors).ExecuteAsync(context);
        }
        catch (ProductNotFoundException error) when (!context.Response.HasStarted)
        {
            await Results.Problem(detail: error.Message, statusCode: 404).ExecuteAsync(context);
        }
        catch (Exception error) when (!context.Response.HasStarted && !context.RequestAborted.IsCancellationRequested)
        {
            logger.LogError(error, "Ошибка при обработке {Path}", context.Request.Path);
            await Results.Problem(title: "Внутренняя ошибка сервиса", statusCode: 500).ExecuteAsync(context);
        }
    }
}
