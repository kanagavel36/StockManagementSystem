using System;
using System.Collections.Generic;

namespace StockManagementSystem.Models;

public partial class CityMaster
{
    public int Id { get; set; }

    public string? City { get; set; }

    public int? StateId { get; set; }

    public virtual IList<Address> Addresses { get; set; } = new List<Address>();

    public virtual StateMaster? State { get; set; }
}
