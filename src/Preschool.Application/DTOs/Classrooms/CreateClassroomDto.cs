using System.ComponentModel.DataAnnotations;

namespace Preschool.Application.DTOs.Classrooms;

public class CreateClassroomDto
{
    [Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required, StringLength(50)]
    public string AgeGroup { get; set; } = string.Empty;

    [Required, Range(1, 200)]
    public int Capacity { get; set; } = 20;

    public int? TeacherId { get; set; }
}