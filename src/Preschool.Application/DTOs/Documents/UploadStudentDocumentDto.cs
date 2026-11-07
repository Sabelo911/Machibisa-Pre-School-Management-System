using System.ComponentModel.DataAnnotations;
using Preschool.Core.Enums;

namespace Preschool.Application.DTOs.Documents;

public class UploadStudentDocumentDto
{
    [Required]
    public int StudentId { get; set; }

    [Required]
    public StudentDocumentType DocumentType { get; set; }

    [StringLength(500)]
    public string? Notes { get; set; }
}