using Preschool.Core.Common;
using Preschool.Core.Enums;

namespace Preschool.Core.Entities;

public class GuardianDocument : BaseEntity
{
    public int GuardianId { get; set; }
    public Guardian Guardian { get; set; } = null!;

    public GuardianDocumentType DocumentType { get; set; }
    public string OriginalFileName { get; set; } = string.Empty;
    public string StoredFileName { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public long FileSizeBytes { get; set; }

    public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
    public string? UploadedByUserId { get; set; }
    public string? Notes { get; set; }
}