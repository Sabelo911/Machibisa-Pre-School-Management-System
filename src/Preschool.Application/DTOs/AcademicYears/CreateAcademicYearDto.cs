using System.ComponentModel.DataAnnotations;

namespace Preschool.Application.DTOs.AcademicYears;

public class CreateAcademicYearDto
{
    [Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required, DataType(DataType.Date)]
    public DateTime StartDate { get; set; } = DateTime.UtcNow.Date;

    [Required, DataType(DataType.Date)]
    public DateTime EndDate { get; set; } = DateTime.UtcNow.Date.AddYears(1).AddDays(-1);
}