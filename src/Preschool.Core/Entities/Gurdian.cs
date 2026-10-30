using Preschool.Core.Common;

namespace Preschool.Core.Entities;

public class Guardian : BaseEntity
{
    public string FullName { get; set; } = string.Empty;
    public string Relationship { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Address { get; set; }
    public bool IsPrimaryContact { get; set; }
    public int StudentId { get; set; }
    public Student Student { get; set; } = null!;
}