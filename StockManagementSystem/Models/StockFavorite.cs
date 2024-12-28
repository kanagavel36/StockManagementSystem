using System;
using System.Collections.Generic;

namespace StockManagementSystem.Models;

public partial class StockFavorite
{
    public int Id { get; set; }

    public int? StockId { get; set; }

    public int? CustomerId { get; set; }

    public bool? IsFavorite { get; set; }

    public virtual User? Customer { get; set; }

    public virtual Stock? Stock { get; set; }
}
