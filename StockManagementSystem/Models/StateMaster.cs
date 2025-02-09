using System;
using System.Collections.Generic;

namespace StockManagementSystem.Models;

public partial class StateMaster
{
    public int Id { get; set; }

    public string? State { get; set; }

    public int? CountryId { get; set; }

    public virtual IList<Address> Addresses { get; set; } = new List<Address>();

    public virtual IList<CityMaster> CityMasters { get; set; } = new List<CityMaster>();

    public virtual CountryMaster? Country { get; set; }
}
