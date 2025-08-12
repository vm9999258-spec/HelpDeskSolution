namespace HelpDeskSolution.Models.Domain.Entities
{
    public class Attachment
    {
        public Guid Id { get; set; }
        public Guid TicketMessageId { get; set; }
        public string FileKey { get; set; } = null!; // S3 key or blob path
        public string FileName { get; set; } = null!;
        public long Size { get; set; }
        public string ContentType { get; set; } = null!;
        public Guid? UploadedBy { get; set; }
    }
}
