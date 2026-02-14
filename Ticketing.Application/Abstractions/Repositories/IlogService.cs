namespace Ticketing.Application.Abstractions.Repositories;

public interface ILogService
{
    Task LogAsync(Guid? userId, string action, string status, string message = "");
}