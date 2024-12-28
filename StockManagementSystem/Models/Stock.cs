using System;
using System.Collections.Generic;

namespace StockManagementSystem.Models;

public partial class Stock
{
    public int Id { get; set; }

    public decimal? ActualPrice { get; set; }

    public decimal? SellingPrice { get; set; }

    public int? Quantity { get; set; }

    public string? StockDisplayContent { get; set; }

    public DateTime? UpdatedDate { get; set; }

    public bool? IsActive { get; set; }

    public virtual IList<CustomerStock> CustomerStocks { get; set; } = new List<CustomerStock>();

    public virtual IList<StockFavorite> StockFavorites { get; set; } = new List<StockFavorite>();
}
