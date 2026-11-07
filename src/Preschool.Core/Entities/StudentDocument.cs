using Preschool.Core.Common;
using Preschool.Core.Enums;

namespace Preschool.Core.Entities;

public class StudentDocument : BaseEntity
{
    public int StudentId { get; set; }
    public Student Student { get; set; } = null!;

    public StudentDocumentType DocumentType { get; set; }
    public string OriginalFileName { get; set; } = string.Empty;
    public string StoredFileName { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public long FileSizeBytes { get; set; }

    public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
    public string? UploadedByUserId { get; set; }
    public string? Notes { get; set; }
}