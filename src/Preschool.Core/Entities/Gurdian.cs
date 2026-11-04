using Preschool.Core.Common;

namespace Preschool.Core.Entities;

public class Guardian : BaseEntity
{
    public string FullName { get; set; } = string.Empty;
    public string IdNumber { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public bool HasWhatsApp { get; set; }
    public string? Email { get; set; }
    public string? Address { get; set; }

    public ICollection<StudentGuardian> StudentLinks { get; set; } = new List<StudentGuardian>();
}