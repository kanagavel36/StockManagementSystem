using System;
using System.Collections.Generic;

namespace StockManagementSystem.Models;

public partial class UserPreference
{
    public int Id { get; set; }

    public string? Name { get; set; }

    public string? MobileNumber { get; set; }
    public String? Email { get; set; }
    public String? Address{  get; set; }
    public bool? IsActive { get; set; }
    public DateTime UpdatedDate { get; set; }

    public virtual IList<User> Users { get; set; } = new List<User>();
}
