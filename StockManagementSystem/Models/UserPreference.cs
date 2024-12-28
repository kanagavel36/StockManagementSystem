using System;
using System.Collections.Generic;

namespace StockManagementSystem.Models;

public partial class UserPreference
{
    public int Id { get; set; }

    public string? DateDisplayFormat { get; set; }

    public string? TimeZone { get; set; }

    public virtual IList<User> Users { get; set; } = new List<User>();
}
