using Preschool.Core.Common;
using Preschool.Core.Enums;

namespace Preschool.Core.Entities;

public class FinancialTransaction : BaseEntity
{
    public FinancialType Type { get; set; }
    public TransactionCategory Category { get; set; }
    public decimal Amount { get; set; }
    public DateTime TransactionDate { get; set; }
    public string Description { get; set; } = string.Empty;
    public PaymentMethod PaymentMethod { get; set; }
    public string? Reference { get; set; }

    public int? StudentId { get; set; }
    public Student? Student { get; set; }

    public int? StaffId { get; set; }
    public Staff? Staff { get; set; }
}