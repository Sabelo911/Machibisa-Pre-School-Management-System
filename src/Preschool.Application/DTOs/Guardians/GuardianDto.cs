namespace Preschool.Application.DTOs.Guardians;

public class GuardianDto
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string IdNumber { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public bool HasWhatsApp { get; set; }
    public string? Email { get; set; }
    public string? Address { get; set; }
    public int StudentCount { get; set; }
}