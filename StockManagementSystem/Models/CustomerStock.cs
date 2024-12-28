using System;
using System.Collections.Generic;

namespace StockManagementSystem.Models;

public partial class CustomerStock
{
    public int Id { get; set; }

    public int? StockId { get; set; }

    public int? CustomerId { get; set; }

    public DateTime? OrderedDate { get; set; }

    public DateTime? ExpectedDate { get; set; }

    public DateTime? SellingDate { get; set; }

    public int? Quantity { get; set; }

    public int? TypeId { get; set; }

    public bool? IsOrder { get; set; }

    public bool? IsSelled { get; set; }

    public virtual User? Customer { get; set; }

    public virtual Stock? Stock { get; set; }

    public virtual MasterStockStatusType? Type { get; set; }
}
