using IPIC.Application.Abstractions;
using IPIC.Application.Reports.Shared;
using FluentValidation;

namespace IPIC.Application.Reports.GetIncidentReport;

public sealed class GetIncidentReportValidator : AbstractValidator<GetIncidentReportQuery>
{
    public GetIncidentReportValidator(ISchoolClock clock)
    {
        RuleFor(x => x.Filters).Custom((filters, context) =>
        {
            if (ReportPeriod.FindError(filters, clock.LocalToday) is { } error)
                context.AddFailure(error);
        });
    }
}
