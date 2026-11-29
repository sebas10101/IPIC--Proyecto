using IPIC.Application.Students.Shared;
using IPIC.Domain.Rules;
using FluentValidation;

namespace IPIC.Application.Students.SearchStudents;

public sealed class SearchStudentsValidator : AbstractValidator<SearchStudentsQuery>
{
    public SearchStudentsValidator()
    {
        RuleFor(x => x.Filters.Status)
            .Must(StudentStatusFilter.IsValid)
            .WithMessage(StudentStatusFilter.InvalidMessage);

        RuleFor(x => x.Filters.Semester)
            .Must(v => v is null || StudentRules.IsValidSemester(v.Value))
            .WithMessage($"El semestre debe estar entre 1 y {StudentRules.MaxSemester}.");
    }
}
