using System.Diagnostics;
using MediatR;
using Microsoft.Extensions.Logging;
using RagChat.Application.Common;

namespace RagChat.Application.Behaviors;

public class LoggingBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
    where TResponse : Result
{
    private readonly ILogger<LoggingBehavior<TRequest, TResponse>> _logger;

    public LoggingBehavior(ILogger<LoggingBehavior<TRequest, TResponse>> logger)
    {
        _logger = logger;
    }

    public async Task<TResponse> Handle(
        TRequest request, 
        RequestHandlerDelegate<TResponse> next, 
        CancellationToken cancellationToken)
    {
        var requestName = typeof(TRequest).Name;

        var uniqueId = Guid.NewGuid().ToString(); 

        _logger.LogInformation("Begin Request Id:{UniqueId} Name:{RequestName}", uniqueId, requestName);

        var timer = new Stopwatch();
        timer.Start();

        try
        {
            var response = await next();

            timer.Stop();

            if (timer.ElapsedMilliseconds > 500)
            {
                _logger.LogWarning(
                    "Long Running Request Id:{UniqueId} Name:{RequestName} ({ElapsedMilliseconds}ms)", 
                    uniqueId, requestName, timer.ElapsedMilliseconds);
            }
            
            if (response is Result result && result.IsFailure)
            {
                 _logger.LogWarning(
                    "Request Failed Logic Id:{UniqueId} Name:{RequestName} Error: {@Error}", 
                    uniqueId, requestName, result.Error);
            }
            else
            {
                _logger.LogInformation(
                    "End Request Id:{UniqueId} Name:{RequestName} ({ElapsedMilliseconds}ms)", 
                    uniqueId, requestName, timer.ElapsedMilliseconds);
            }

            return response;
        }
        catch (Exception ex)
        {
            timer.Stop();

            _logger.LogError(
                ex, 
                "Unhandled Exception Request Id:{UniqueId} Name:{RequestName} ({ElapsedMilliseconds}ms)", 
                uniqueId, requestName, timer.ElapsedMilliseconds);
            
            throw;
        }
    }
}
