using System;
using System.Collections.Generic;

namespace StockManagementSystem.Models;

public partial class CountyMaster
{
    public int Id { get; set; }

    public string? County { get; set; }

    public virtual IList<Address> Addresses { get; set; } = new List<Address>();

    public virtual IList<StateMaster> StateMasters { get; set; } = new List<StateMaster>();
}
