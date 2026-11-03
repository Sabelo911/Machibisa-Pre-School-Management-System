using System.ComponentModel.DataAnnotations;

namespace Preschool.Application.DTOs.AcademicYears;

public class UpdateAcademicYearDto
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required, DataType(DataType.Date)]
    public DateTime StartDate { get; set; }

    [Required, DataType(DataType.Date)]
    public DateTime EndDate { get; set; }
}