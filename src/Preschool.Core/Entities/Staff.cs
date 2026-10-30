using Preschool.Core.Common;

namespace Preschool.Core.Entities;

public class Staff : BaseEntity
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public DateTime HireDate { get; set; }
    public decimal Salary { get; set; }
    public bool IsActive { get; set; } = true;

    public ICollection<Classroom> Classrooms { get; set; } = new List<Classroom>();
    public ICollection<YearPlan> YearPlans { get; set; } = new List<YearPlan>();

    public string FullName => $"{FirstName} {LastName}";
}