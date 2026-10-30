using Preschool.Core.Common;
using Preschool.Core.Enums;

namespace Preschool.Core.Entities;

public class SupplyTransaction : BaseEntity
{
    public int SupplyId { get; set; }
    public Supply Supply { get; set; } = null!;
    public int Quantity { get; set; }
    public TransactionType Type { get; set; }
    public decimal UnitCost { get; set; }
    public DateTime TransactionDate { get; set; }
    public string? Notes { get; set; }
}