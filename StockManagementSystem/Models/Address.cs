using System;
using System.Collections.Generic;

namespace StockManagementSystem.Models;

public partial class Address
{
    public int Id { get; set; }

    public string? Content { get; set; }

    public int? CityId { get; set; }

    public int? StateId { get; set; }

    public int? CountryId { get; set; }

    public string? Pincode { get; set; }

    public virtual CityMaster? City { get; set; }

    public virtual CountryMaster? Country { get; set; }

    public virtual StateMaster? State { get; set; }

    public virtual IList<User> Users { get; set; } = new List<User>();
}
