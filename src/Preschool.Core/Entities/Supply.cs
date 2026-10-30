using Preschool.Core.Common;

namespace Preschool.Core.Entities;

public class Supply : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Unit { get; set; } = string.Empty;
    public int QuantityInStock { get; set; }
    public int ReorderLevel { get; set; }
    public decimal UnitCost { get; set; }
    public string? Supplier { get; set; }

    public ICollection<SupplyTransaction> Transactions { get; set; } = new List<SupplyTransaction>();
}