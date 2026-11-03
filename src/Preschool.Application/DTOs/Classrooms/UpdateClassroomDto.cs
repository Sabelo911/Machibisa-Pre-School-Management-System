using System.ComponentModel.DataAnnotations;

namespace Preschool.Application.DTOs.Classrooms;

public class UpdateClassroomDto
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required, StringLength(50)]
    public string AgeGroup { get; set; } = string.Empty;

    [Required, Range(1, 200)]
    public int Capacity { get; set; }

    public int? TeacherId { get; set; }
}