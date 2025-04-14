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
    public int? CountryId { get;  set; }
    public int?  StateId { get;  set; }
    public string AddressContent { get; set; } = null!;
    public int? CityId { get;  set; } 
    public int? Pincode { get; set; }
    public string? ProfileImageUrl { get; set; }
    public IFormFile? ProfileImage { get; set; }
    public string? RoleIds { get; set; }
    public string? AadhaarNumber { get; set; }
    public string? PanNumber { get; set; }
    public string? BankAccountNumber { get; set; }

}
public class UserDetails
{
    public string AddressContent { get; set; } = null!;
    public string City { get; set; } = null!;
    public string State { get; set; } = null!;
    public string Country { get; set; } = null!;
    public string SelectedRoles { get; set; } = null!;
    public string SelectedClaims { get; set; } = null!;
    public int? CountryId { get; set; }
    public int? StateId { get; set; }
    public int? CityId { get; set; }
    public int Id { get; set; } // UserId from the query
    public string? Name { get; set; } // UserName
    public string? Email { get; set; } // UserEmail
    public decimal? Salary { get; set; } // UserSalary - Make nullable!
    public string? MobileNumber { get; set; } // Mobile
    public string? Password { get; set; } // Password - Consider security implications
    public string? Type { get; set; } // UserType (from Master_UserType)
    public int? TypeId { get; set; } // UserType (from Master_UserType)
    public string? DateFormat { get; set; } // DateDisplayFormat (from UserPreference)
    public string? TimeZone { get; set; } // TimeZone (from UserPreference)
    public string? UserAddress { get; set; } // dbo.GetFormattedAddress(u.id)
    public string? RoleIds { get; set; } // STRING_AGG(r.id, ',')
    public string? RoleNames { get; set; } // STRING_AGG(r.Name, ',')
    public string? ClaimIds { get; set; } // STRING_AGG(c.Id, ',')
    public string? ClaimNames { get; set; } // STRING_AGG(c.name, ',')
    public string? UpdatedBy { get; set; }
    public bool? Status { get; set; }
    public string? Pincode { get; set; }
    public string? ProfileImageUrl { get; set; }
    public string? AadharNumber { get; set; }
    public string? PanNumber { get; set; }
    public string? BankAccountNumber { get; set; }

    public DateTime UpdatedDate { get; set; }

    // Removed properties that weren't present in the SQL query's SELECT statement
}