using System;
using System.Collections.Generic;

namespace StockManagementSystem.Models;

public partial class MasterUserType
{
    public int Id { get; set; }

    public string? UserType { get; set; }

    public virtual IList<User> Users { get; set; } = new List<User>();
}
