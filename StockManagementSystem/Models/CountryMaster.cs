using System;
using System.Collections.Generic;

namespace StockManagementSystem.Models;

public partial class CountryMaster
{
    public int Id { get; set; }

    public string? country { get; set; }

    public virtual IList<Address> Addresses { get; set; } = new List<Address>();

    public virtual IList<StateMaster> StateMasters { get; set; } = new List<StateMaster>();
}
