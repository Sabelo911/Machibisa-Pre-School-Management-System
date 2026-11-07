using System.ComponentModel.DataAnnotations;
using Preschool.Core.Enums;

namespace Preschool.Application.DTOs.Documents;

public class UploadGuardianDocumentDto
{
    [Required]
    public int GuardianId { get; set; }

    [Required]
    public GuardianDocumentType DocumentType { get; set; }

    [StringLength(500)]
    public string? Notes { get; set; }
}