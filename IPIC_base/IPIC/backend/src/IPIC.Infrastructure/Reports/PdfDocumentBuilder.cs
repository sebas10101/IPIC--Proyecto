using System.Globalization;
using System.Text;

namespace IPIC.Infrastructure.Reports;

/// <summary>
/// Constructor mínimo de PDF (A4 horizontal, fuentes Helvetica estándar, sin dependencias externas).
/// Solo sabe dibujar: no conoce nada de reportes ni de la escuela (responsabilidad única).
/// </summary>
public sealed class PdfDocumentBuilder
{
    public const double PageWidth = 842;
    public const double PageHeight = 595;
    public const double Margin = 36;
    private const double FooterSpace = 40;

    private readonly List<StringBuilder> _pages = new();
    private StringBuilder _current = new();

    public PdfDocumentBuilder()
    {
        NewPage();
    }

    /// <summary>Distancia (en puntos) desde el borde superior de la página hasta el cursor.</summary>
    public double Top { get; set; }

    public void NewPage()
    {
        _current = new StringBuilder();
        _pages.Add(_current);
        Top = Margin;
    }

    public bool Fits(double height) => Top + height <= PageHeight - FooterSpace;

    public void FillRect(double x, double top, double width, double height, double r, double g, double b)
    {
        var y = PageHeight - top - height;
        _current.Append(CultureInfo.InvariantCulture,
            $"q {N(r)} {N(g)} {N(b)} rg {N(x)} {N(y)} {N(width)} {N(height)} re f Q\n");
    }

    /// <summary>Escribe texto; <paramref name="baselineTop"/> es la distancia de la línea base al borde superior.</summary>
    public void Text(double x, double baselineTop, double size, bool bold, string text, double r = 0, double g = 0, double b = 0)
    {
        var y = PageHeight - baselineTop;
        _current.Append(CultureInfo.InvariantCulture,
            $"{N(r)} {N(g)} {N(b)} rg BT /{(bold ? "F2" : "F1")} {N(size)} Tf {N(x)} {N(y)} Td ({Escape(text)}) Tj ET\n");
    }

    /// <summary>Recorta el texto para que quepa en el ancho dado (aproximación para Helvetica).</summary>
    public static string Fit(string text, double width, double size)
    {
        var max = Math.Max(1, (int)(width / (size * 0.5)));
        return text.Length <= max ? text : text[..Math.Max(1, max - 3)] + "...";
    }

    public byte[] Build()
    {
        var contents = new List<string>();
        for (var i = 0; i < _pages.Count; i++)
        {
            var label = Escape("Página " + (i + 1) + " de " + _pages.Count);
            var page = new StringBuilder(_pages[i].ToString());
            page.Append(CultureInfo.InvariantCulture, $"0.4 0.4 0.4 rg BT /F1 8 Tf {N(Margin)} 20 Td ({label}) Tj ET\n");
            contents.Add(page.ToString());
        }

        return Assemble(contents);
    }

    // Objetos: 1 catálogo, 2 páginas, 3 y 4 fuentes, luego (página, contenido) por cada página.
    private static byte[] Assemble(IReadOnlyList<string> contents)
    {
        using var ms = new MemoryStream();
        var offsets = new List<long>();

        void Write(string s)
        {
            var bytes = Encoding.Latin1.GetBytes(s);
            ms.Write(bytes, 0, bytes.Length);
        }

        void Begin(int number)
        {
            offsets.Add(ms.Position);
            Write($"{number} 0 obj\n");
        }

        Write("%PDF-1.4\n");

        var kids = string.Join(" ", Enumerable.Range(0, contents.Count).Select(i => $"{5 + 2 * i} 0 R"));

        Begin(1);
        Write("<< /Type /Catalog /Pages 2 0 R >>\nendobj\n");
        Begin(2);
        Write($"<< /Type /Pages /Kids [{kids}] /Count {contents.Count} >>\nendobj\n");
        Begin(3);
        Write("<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica /Encoding /WinAnsiEncoding >>\nendobj\n");
        Begin(4);
        Write("<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica-Bold /Encoding /WinAnsiEncoding >>\nendobj\n");

        for (var i = 0; i < contents.Count; i++)
        {
            Begin(5 + 2 * i);
            Write($"<< /Type /Page /Parent 2 0 R /MediaBox [0 0 {N(PageWidth)} {N(PageHeight)}] " +
                  $"/Resources << /Font << /F1 3 0 R /F2 4 0 R >> >> /Contents {6 + 2 * i} 0 R >>\nendobj\n");

            var stream = Encoding.Latin1.GetBytes(contents[i]);
            Begin(6 + 2 * i);
            Write($"<< /Length {stream.Length} >>\nstream\n");
            ms.Write(stream, 0, stream.Length);
            Write("\nendstream\nendobj\n");
        }

        var xref = ms.Position;
        var total = offsets.Count + 1;
        var sb = new StringBuilder();
        sb.Append($"xref\n0 {total}\n0000000000 65535 f \n");
        foreach (var offset in offsets)
            sb.Append(offset.ToString("D10", CultureInfo.InvariantCulture)).Append(" 00000 n \n");
        sb.Append($"trailer\n<< /Size {total} /Root 1 0 R >>\nstartxref\n{xref}\n%%EOF\n");
        Write(sb.ToString());

        return ms.ToArray();
    }

    private static string N(double value) => value.ToString("0.###", CultureInfo.InvariantCulture);

    // Latin-1 cubre los acentos y la ñ; lo que no existe se convierte en "?".
    private static string Escape(string text)
    {
        var sb = new StringBuilder(text.Length);
        foreach (var c in text)
        {
            if (c == '\\' || c == '(' || c == ')') sb.Append('\\').Append(c);
            else if (c < ' ') sb.Append(' ');
            else sb.Append(c);
        }

        return sb.ToString();
    }
}
