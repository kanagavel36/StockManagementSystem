using System;
using System.Collections.Generic;

namespace StockManagementSystem.Models;

public partial class User
{
    public int Id { get; set; }

    public string? Name { get; set; }

    public string? MobileNumber { get; set; }

    public string? Email { get; set; }

    public decimal? Salary { get; set; }

    public int? UserTypeId { get; set; }

    public int? PreferenceId { get; set; }

    public int? AddressId { get; set; }

    public string? UpdatedBy { get; set; }

    public DateTime UpdatedDate { get; set; }

    public string? Password { get; set; }

    public bool? IsActive { get; set; }

    public virtual Address? Address { get; set; }


    public virtual IList<CustomerStock> CustomerStocks { get; set; } = new List<CustomerStock>();

    public virtual UserPreference? Preference { get; set; }

    public virtual IList<StockFavorite> StockFavorites { get; set; } = new List<StockFavorite>();

    public virtual IList<UserRole> UserRoles { get; set; } = new List<UserRole>();

    public virtual MasterUserType? UserType { get; set; }
    public virtual IList<UserPreference> UserPreference { get; set; } = new List<UserPreference>();

}
