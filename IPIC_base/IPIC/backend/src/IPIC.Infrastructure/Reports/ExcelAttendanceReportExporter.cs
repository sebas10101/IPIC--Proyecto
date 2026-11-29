using IPIC.Application.DTOs;
using IPIC.Application.Abstractions;

namespace IPIC.Infrastructure.Reports;

/// <summary>Exporta el reporte de asistencia como libro de Excel editable (.xlsx) para análisis administrativo.</summary>
public class ExcelAttendanceReportExporter : IAttendanceReportExporter
{
    private const string ContentTypeXlsx = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

    // "excel" y "xls" se aceptan como sinónimos de xlsx.
    public IReadOnlyCollection<string> Formats { get; } = ["xlsx", "excel", "xls"];

    public ReportFileDto Export(AttendanceReportDto report)
    {
        var sheets = new List<XlsxSheet> { BuildSummary(report), BuildStudents(report) };

        return new ReportFileDto
        {
            FileName = $"reporte-asistencia_{report.From}_{report.To}.xlsx",
            ContentType = ContentTypeXlsx,
            Content = XlsxWorkbookWriter.Write(sheets)
        };
    }

    private static XlsxCell T(string text, XlsxStyle style = XlsxStyle.Normal) => new(text, style);
    private static XlsxCell I(int value) => new(value);
    private static XlsxCell D(double value) => new(value, XlsxStyle.Decimal);

    private static XlsxSheet BuildSummary(AttendanceReportDto report)
    {
        var sheet = new XlsxSheet("Resumen", new double[] { 26, 14, 14, 14, 14, 16 });
        var s = report.Summary;

        sheet.Rows.Add(new[] { T("IPIC - Reporte de asistencia", XlsxStyle.Title) });
        sheet.Rows.Add(new[] { T("Periodo", XlsxStyle.Bold), T($"{report.From} al {report.To}") });
        sheet.Rows.Add(new[] { T("Especialidad", XlsxStyle.Bold), T(string.IsNullOrWhiteSpace(report.Specialty) ? "Todas" : report.Specialty!) });
        sheet.Rows.Add(new[] { T("Semestre", XlsxStyle.Bold), T(report.Semester?.ToString() ?? "Todos") });
        sheet.Rows.Add(Array.Empty<XlsxCell>());

        sheet.Rows.Add(new[] { T("Días escolares", XlsxStyle.Bold), I(s.SchoolDays) });
        sheet.Rows.Add(new[] { T("Alumnos activos", XlsxStyle.Bold), I(s.TotalStudents) });
        sheet.Rows.Add(new[] { T("Presencias", XlsxStyle.Bold), I(s.Presences) });
        sheet.Rows.Add(new[] { T("Retardos", XlsxStyle.Bold), I(s.Lates) });
        sheet.Rows.Add(new[] { T("Ausencias", XlsxStyle.Bold), I(s.Absences) });
        sheet.Rows.Add(new[] { T("Registros manuales", XlsxStyle.Bold), I(s.ManualRecords) });
        sheet.Rows.Add(new[] { T("% Asistencia", XlsxStyle.Bold), D(s.AttendancePercent) });
        sheet.Rows.Add(Array.Empty<XlsxCell>());

        AddGroups(sheet, "Por especialidad", report.BySpecialty);
        sheet.Rows.Add(Array.Empty<XlsxCell>());
        AddGroups(sheet, "Por semestre", report.BySemester);

        return sheet;
    }

    private static void AddGroups(XlsxSheet sheet, string title, IReadOnlyList<ReportGroupDto> groups)
    {
        sheet.Rows.Add(new[]
        {
            T(title, XlsxStyle.Header), T("Alumnos", XlsxStyle.Header), T("Presencias", XlsxStyle.Header),
            T("Retardos", XlsxStyle.Header), T("Ausencias", XlsxStyle.Header), T("% Asistencia", XlsxStyle.Header)
        });

        foreach (var g in groups)
            sheet.Rows.Add(new[] { T(g.Label), I(g.Students), I(g.Presences), I(g.Lates), I(g.Absences), D(g.AttendancePercent) });
    }

    private static XlsxSheet BuildStudents(AttendanceReportDto report)
    {
        var sheet = new XlsxSheet("Alumnos", new double[] { 12, 34, 22, 10, 18, 11, 11, 18, 13 }, freezeFirstRow: true);

        sheet.Rows.Add(new[]
        {
            T("Matrícula", XlsxStyle.Header), T("Alumno", XlsxStyle.Header), T("Especialidad", XlsxStyle.Header),
            T("Semestre", XlsxStyle.Header), T("Días con asistencia", XlsxStyle.Header), T("Retardos", XlsxStyle.Header),
            T("Ausencias", XlsxStyle.Header), T("Registros manuales", XlsxStyle.Header), T("% Asistencia", XlsxStyle.Header)
        });

        foreach (var r in report.Students)
        {
            sheet.Rows.Add(new[]
            {
                T(r.Matricula), T(r.StudentName), T(r.Specialty), I(r.Semester), I(r.DaysPresent),
                I(r.Lates), I(r.Absences), I(r.ManualRecords), D(r.AttendancePercent)
            });
        }

        return sheet;
    }
}
