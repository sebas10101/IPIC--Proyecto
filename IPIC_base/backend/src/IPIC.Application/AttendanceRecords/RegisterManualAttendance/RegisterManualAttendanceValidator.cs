using IPIC.Domain.Rules;
using FluentValidation;

namespace IPIC.Application.AttendanceRecords.RegisterManualAttendance;

public sealed class RegisterManualAttendanceValidator : AbstractValidator<RegisterManualAttendanceCommand>
{
    public RegisterManualAttendanceValidator()
    {
        RuleFor(x => x.Reason)
            .Must(v => (v ?? string.Empty).Trim().Length >= 5)
            .WithMessage("Indica el motivo del registro manual (mínimo 5 caracteres).");

        RuleFor(x => x)
            .Must(x => x.StudentId.GetValueOrDefault() != Guid.Empty || !string.IsNullOrWhiteSpace(x.Matricula))
            .WithMessage("Indica el alumno (studentId o matrícula).");

        RuleFor(x => x.Type)
            .Must(v => MovementTypes.Parse(v!) is not null)
            .When(x => !string.IsNullOrWhiteSpace(x.Type))
            .WithMessage(MovementTypes.InvalidTypeMessage);
    }
}
