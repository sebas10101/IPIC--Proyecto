using IPIC.Application.Students.Shared;
using IPIC.Domain.Rules;
using FluentValidation;

namespace IPIC.Application.Students.GetStudentsBySemester;

public sealed class GetStudentsBySemesterValidator : AbstractValidator<GetStudentsBySemesterQuery>
{
    public GetStudentsBySemesterValidator()
    {
        RuleFor(x => x.Status)
            .Must(StudentStatusFilter.IsValid)
            .WithMessage(StudentStatusFilter.InvalidMessage);

        RuleFor(x => x.Semester)
            .Must(v => v is null || StudentRules.IsValidSemester(v.Value))
            .WithMessage($"El semestre debe estar entre 1 y {StudentRules.MaxSemester}.");
    }
}
