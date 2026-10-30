using Preschool.Core.Common;

namespace Preschool.Core.Entities;

public class Certificate : BaseEntity
{
    public int StudentId { get; set; }
    public Student Student { get; set; } = null!;
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime IssueDate { get; set; }
    public string? IssuedBy { get; set; }
    public string? TemplatePath { get; set; }
}