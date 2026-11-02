using System.ComponentModel.DataAnnotations;

namespace Preschool.Application.DTOs.Staff;

public class UpdateStaffDto
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string FirstName { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string LastName { get; set; } = string.Empty;

    [Required, StringLength(50)]
    public string Role { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(200)]
    public string Email { get; set; } = string.Empty;

    [Required, Phone, StringLength(30)]
    public string PhoneNumber { get; set; } = string.Empty;

    [Required, DataType(DataType.Date)]
    public DateTime HireDate { get; set; }

    [Required, Range(0, 10_000_000)]
    public decimal Salary { get; set; }

    public bool IsActive { get; set; }
}