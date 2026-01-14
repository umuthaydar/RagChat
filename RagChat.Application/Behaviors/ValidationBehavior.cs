using FluentValidation;
using MediatR;
using RagChat.Application.Common;

namespace RagChat.Application.Behaviors;

public class ValidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
    where TResponse : Result
{
    private readonly IEnumerable<IValidator<TRequest>> _validators;

    public ValidationBehavior(IEnumerable<IValidator<TRequest>> validators)
    {
        _validators = validators;
    }

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        if (!_validators.Any())
        {
            return await next();
        }

        var context = new ValidationContext<TRequest>(request);

        var validationResults = await Task.WhenAll(
            _validators.Select(v => v.ValidateAsync(context, cancellationToken)));

        var failures = validationResults
            .SelectMany(r => r.Errors)
            .Where(f => f != null)
            .ToList();

        if (failures.Count != 0)
        {
            var errorsDictionary = failures
                .GroupBy(e => e.PropertyName, e => e.ErrorMessage)
                .ToDictionary(
                    failureGroup => failureGroup.Key, 
                    failureGroup => string.Join(", ", failureGroup.Distinct().ToArray())
                );

            var error = Error.Validation("One or more validation errors occurred.", errorsDictionary);

            var resultType = typeof(TResponse);

            if (resultType.IsGenericType && resultType.GetGenericTypeDefinition() == typeof(Result<>))
            {
                var failureMethod = resultType.GetMethod("Failure", [typeof(Error)]);
                if (failureMethod != null)
                {
                    return (TResponse)failureMethod.Invoke(null, [error])!;
                }
            }
            else if (resultType == typeof(Result))
            {
                return (TResponse)Result.Failure(error);
            }
        }

        return await next();
    }
}
