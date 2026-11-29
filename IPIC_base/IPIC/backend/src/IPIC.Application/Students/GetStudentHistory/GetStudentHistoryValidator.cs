using IPIC.Domain.Rules;
using FluentValidation;

namespace IPIC.Application.Students.GetStudentHistory;

public sealed class GetStudentHistoryValidator : AbstractValidator<GetStudentHistoryQuery>
{
    public GetStudentHistoryValidator()
    {
        RuleFor(x => x)
            .Must(x => !(x.From.HasValue && x.To.HasValue && x.From.Value.Date > x.To.Value.Date))
            .WithMessage("La fecha inicial no puede ser posterior a la fecha final.");

        RuleFor(x => x.Type)
            .Must(v => MovementTypes.Parse(v!) is not null)
            .When(x => !string.IsNullOrWhiteSpace(x.Type))
            .WithMessage(MovementTypes.InvalidTypeMessage);
    }
}
