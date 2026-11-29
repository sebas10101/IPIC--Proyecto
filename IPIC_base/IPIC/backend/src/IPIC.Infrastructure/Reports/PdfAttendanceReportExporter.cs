using System.Globalization;
using IPIC.Application.DTOs;
using IPIC.Application.Abstractions;

namespace IPIC.Infrastructure.Reports;

/// <summary>Exporta el reporte de asistencia como PDF formal (para impresión o entrega).</summary>
public class PdfAttendanceReportExporter : IAttendanceReportExporter
{
    private const double Margin = PdfDocumentBuilder.Margin;
    private const double RowHeight = 17;
    private const double FontSize = 8.5;

    public IReadOnlyCollection<string> Formats { get; } = ["pdf"];

    public ReportFileDto Export(AttendanceReportDto report)
    {
        var pdf = new PdfDocumentBuilder();

        DrawHeader(pdf, report);
        DrawSummary(pdf, report.Summary);

        DrawSection(pdf, "Comparativo por especialidad");
        DrawTable(pdf, GroupHeaders, GroupWidths, report.BySpecialty.Select(GroupRow).ToList());

        DrawSection(pdf, "Comparativo por semestre");
        DrawTable(pdf, GroupHeaders, GroupWidths, report.BySemester.Select(GroupRow).ToList());

        DrawSection(pdf, "Detalle por alumno");
        DrawTable(pdf, StudentHeaders, StudentWidths, report.Students.Select(StudentRow).ToList());

        return new ReportFileDto
        {
            FileName = $"reporte-asistencia_{report.From}_{report.To}.pdf",
            ContentType = "application/pdf",
            Content = pdf.Build()
        };
    }

    private static readonly string[] GroupHeaders = { "Grupo", "Alumnos", "Presencias", "Retardos", "Ausencias", "% Asistencia" };
    private static readonly double[] GroupWidths = { 200, 80, 90, 80, 80, 90 };

    private static readonly string[] StudentHeaders =
        { "Matrícula", "Alumno", "Especialidad", "Sem.", "Días asist.", "Retardos", "Ausencias", "Manuales", "% Asist." };
    private static readonly double[] StudentWidths = { 70, 210, 130, 40, 65, 55, 60, 60, 55 };

    private static string[] GroupRow(ReportGroupDto g) => new[]
    {
        g.Label, Num(g.Students), Num(g.Presences), Num(g.Lates), Num(g.Absences), Pct(g.AttendancePercent)
    };

    private static string[] StudentRow(StudentReportRowDto s) => new[]
    {
        s.Matricula, s.StudentName, s.Specialty, Num(s.Semester), Num(s.DaysPresent),
        Num(s.Lates), Num(s.Absences), Num(s.ManualRecords), Pct(s.AttendancePercent)
    };

    private static void DrawHeader(PdfDocumentBuilder pdf, AttendanceReportDto report)
    {
        pdf.FillRect(0, 0, PdfDocumentBuilder.PageWidth, 70, 0.353, 0.059, 0.110);
        pdf.Text(Margin, 32, 18, true, "IPIC - Control Escolar", 1, 1, 1);
        pdf.Text(Margin, 52, 11, false, "Reporte de asistencia", 0.88, 0.72, 0.29);

        pdf.Top = 92;
        pdf.Text(Margin, pdf.Top, 10, true, $"Periodo: {report.From} al {report.To}");
        pdf.Top += 14;

        var filters = new List<string>();
        if (!string.IsNullOrWhiteSpace(report.Specialty)) filters.Add($"Especialidad: {report.Specialty}");
        if (report.Semester.HasValue) filters.Add($"Semestre: {report.Semester}");
        pdf.Text(Margin, pdf.Top, 10, false, filters.Count == 0 ? "Filtros: todos los alumnos activos" : "Filtros: " + string.Join("  |  ", filters));
        pdf.Top += 24;
    }

    private static void DrawSummary(PdfDocumentBuilder pdf, ReportSummaryDto s)
    {
        var items = new (string Label, string Value)[]
        {
            ("Días escolares", Num(s.SchoolDays)), ("Alumnos", Num(s.TotalStudents)),
            ("Presencias", Num(s.Presences)), ("Retardos", Num(s.Lates)),
            ("Ausencias", Num(s.Absences)), ("Registros manuales", Num(s.ManualRecords)),
            ("Asistencia", Pct(s.AttendancePercent))
        };

        var boxWidth = (PdfDocumentBuilder.PageWidth - 2 * Margin - 6 * 8) / 7;
        for (var i = 0; i < items.Length; i++)
        {
            var x = Margin + i * (boxWidth + 8);
            pdf.FillRect(x, pdf.Top, boxWidth, 44, 0.96, 0.93, 0.86);
            pdf.Text(x + 6, pdf.Top + 15, 8, false, items[i].Label, 0.35, 0.35, 0.35);
            pdf.Text(x + 6, pdf.Top + 36, 15, true, items[i].Value, 0.353, 0.059, 0.110);
        }

        pdf.Top += 44 + 22;
    }

    private static void DrawSection(PdfDocumentBuilder pdf, string title)
    {
        if (!pdf.Fits(RowHeight * 3)) pdf.NewPage();
        pdf.Text(Margin, pdf.Top + 10, 12, true, title, 0.353, 0.059, 0.110);
        pdf.Top += 18;
    }

    private static void DrawTable(PdfDocumentBuilder pdf, string[] headers, double[] widths, IReadOnlyList<string[]> rows)
    {
        var totalWidth = widths.Sum();

        void DrawHead()
        {
            pdf.FillRect(Margin, pdf.Top, totalWidth, RowHeight, 0.353, 0.059, 0.110);
            DrawCells(pdf, headers, widths, true, 1, 1, 1);
            pdf.Top += RowHeight;
        }

        if (!pdf.Fits(RowHeight * 2)) pdf.NewPage();
        DrawHead();

        for (var i = 0; i < rows.Count; i++)
        {
            if (!pdf.Fits(RowHeight))
            {
                pdf.NewPage();
                DrawHead();
            }

            if (i % 2 == 1) pdf.FillRect(Margin, pdf.Top, totalWidth, RowHeight, 0.97, 0.95, 0.91);
            DrawCells(pdf, rows[i], widths, false, 0.1, 0.1, 0.1);
            pdf.Top += RowHeight;
        }

        pdf.Top += 14;
    }

    private static void DrawCells(PdfDocumentBuilder pdf, string[] cells, double[] widths, bool bold, double r, double g, double b)
    {
        var x = Margin;
        for (var i = 0; i < cells.Length; i++)
        {
            pdf.Text(x + 4, pdf.Top + 12, FontSize, bold, PdfDocumentBuilder.Fit(cells[i], widths[i] - 8, FontSize), r, g, b);
            x += widths[i];
        }
    }

    private static string Num(int value) => value.ToString(CultureInfo.InvariantCulture);

    private static string Pct(double value) => value.ToString("0.0", CultureInfo.InvariantCulture) + " %";
}
