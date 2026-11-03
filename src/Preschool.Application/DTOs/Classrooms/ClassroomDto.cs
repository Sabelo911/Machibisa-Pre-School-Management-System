namespace Preschool.Application.DTOs.Classrooms;

public class ClassroomDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string AgeGroup { get; set; } = string.Empty;
    public int Capacity { get; set; }
    public int? TeacherId { get; set; }
    public string? TeacherName { get; set; }
    public int StudentCount { get; set; }
}