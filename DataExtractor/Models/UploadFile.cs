namespace DataExtractor.Models
{
    public class UploadFile
    {
        public int Id { get; set; }
        public string FileName { get; set; } = null!;
        public string Hash { get; set; } = null!;
        public DateTime UploadedAt { get; set; }
        public int StatusId { get; set; }
        public Status Status { get; set; } = null!;

        public UploadFile(string fileName, string hash)
        {
            FileName = fileName;
            Hash = hash;
            UploadedAt = DateTime.UtcNow;
            StatusId = 1;
        }

        public UploadFile() { }
    }
}
