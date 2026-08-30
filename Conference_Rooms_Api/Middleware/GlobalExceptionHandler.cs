using Conference_Rooms_Api.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace ConferenceRoomBooking.Middleware;

/// <summary>Единственное место преобразования исключений в HTTP-ответы.</summary>
public sealed class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken ct)
    {
        var (statusCode, title) = exception switch
        {
            DomainException domainEx => (domainEx.StatusCode, "Ошибка бизнес-логики"),
            _ => (StatusCodes.Status500InternalServerError, "Внутренняя ошибка сервера")
        };

        if (statusCode >= 500)
            logger.LogError(exception, "Необработанная ошибка");

        await Results.Problem(
            title: title,
            detail: statusCode < 500 ? exception.Message : "Обратитесь в поддержку.",
            statusCode: statusCode).ExecuteAsync(context);

        return true;
    }
}

