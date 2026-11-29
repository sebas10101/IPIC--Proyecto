using FluentValidation;
using MediatR;

namespace IPIC.Application.Common;

public sealed class ValidationBehavior<TRequest, TResponse>(IEnumerable<IValidator<TRequest>> validators)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        var errors = new List<string>();

        foreach (var validator in validators)
        {
            var result = await validator.ValidateAsync(request, cancellationToken);
            errors.AddRange(result.Errors.Select(e => e.ErrorMessage));
        }

        if (errors.Count > 0)
            throw new BusinessException(Join(errors.Distinct().ToList()));

        return await next();
    }

    // Un mensaje se respeta tal cual; varios se unen con "; " sin dejar puntos intermedios.
    private static string Join(List<string> errors) =>
        errors.Count == 1 ? errors[0] : $"{string.Join("; ", errors.Select(e => e.TrimEnd('.')))}.";
}
