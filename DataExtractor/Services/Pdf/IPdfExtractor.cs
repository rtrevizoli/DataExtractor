namespace DataExtractor.Services.Pdf
{
    public interface IPdfExtractor
    {
        Task ExtractAsync(string pdfFileName, CancellationToken token);
    }
}
