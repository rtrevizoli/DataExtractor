namespace DataExtractor.Models
{
    public class UploadFile
    {
        public int Id { get; set; }
        public string FileName { get; set; } = null!;
        public string Hash { get; set; } = null!;
        public DateTime UploadedAt { get; set; }

        public UploadFile(IFormFile file, string hash)
        {
            FileName = file.FileName;
            Hash = hash;
            UploadedAt = DateTime.UtcNow;
        }

        public UploadFile() { }
    }
}
