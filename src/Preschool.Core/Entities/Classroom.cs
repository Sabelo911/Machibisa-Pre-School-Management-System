using Preschool.Core.Common;

namespace Preschool.Core.Entities;

public class Classroom : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string AgeGroup { get; set; } = string.Empty;
    public int Capacity { get; set; }
    public int? TeacherId { get; set; }
    public Staff? Teacher { get; set; }
    public ICollection<Student> Students { get; set; } = new List<Student>();
}