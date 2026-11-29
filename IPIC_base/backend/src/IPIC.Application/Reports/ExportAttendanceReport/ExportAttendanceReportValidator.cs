using IPIC.Application.Abstractions;
using IPIC.Application.Reports.Shared;
using FluentValidation;

namespace IPIC.Application.Reports.ExportAttendanceReport;

public sealed class ExportAttendanceReportValidator : AbstractValidator<ExportAttendanceReportQuery>
{
    public ExportAttendanceReportValidator(IEnumerable<IAttendanceReportExporter> exporters, ISchoolClock clock)
    {
        RuleFor(x => x.Format)
            .Must(format => exporters.Find(format) is not null)
            .WithMessage("El reporte solo se puede exportar en formato PDF o Excel.");

        RuleFor(x => x.Filters).Custom((filters, context) =>
        {
            if (ReportPeriod.FindError(filters, clock.LocalToday) is { } error)
                context.AddFailure(error);
        });
    }
}
