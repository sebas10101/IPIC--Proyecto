using IPIC.Application.Abstractions;
using IPIC.Application.Reports.Shared;
using FluentValidation;

namespace IPIC.Application.Reports.GetAttendanceReport;

public sealed class GetAttendanceReportValidator : AbstractValidator<GetAttendanceReportQuery>
{
    public GetAttendanceReportValidator(ISchoolClock clock)
    {
        RuleFor(x => x.Filters).Custom((filters, context) =>
        {
            if (ReportPeriod.FindError(filters, clock.LocalToday) is { } error)
                context.AddFailure(error);
        });
    }
}
