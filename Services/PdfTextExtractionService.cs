using UglyToad.PdfPig;

namespace DevMind.API.Services;

public sealed class PdfTextExtractionService
{
    public string ExtractText(Stream pdfStream)
    {
        using var document = PdfDocument.Open(pdfStream);

        var pages = document.GetPages();

        return string.Join(
            Environment.NewLine,
            pages.Select(page => page.Text));
    }
}