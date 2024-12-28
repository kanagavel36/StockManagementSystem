using System;
using System.Collections.Generic;

namespace StockManagementSystem.Models;

public partial class MasterStockStatusType
{
    public int Id { get; set; }

    public string? Type { get; set; }

    public virtual IList<CustomerStock> CustomerStocks { get; set; } = new List<CustomerStock>();
}
