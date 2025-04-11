using System;
using System.Collections.Generic;

namespace StockManagementSystem.Models;

public partial class Role
{
    public int Id { get; set; }

    public string? Name { get; set; }
    
    public string? Description { get; set; }
    
    public string? LastUpdatedBy { get; set; }
    
    public DateTime LastUpdated { get; set; }
    public bool? IsActive { get; set; }
    public string? claimIds { get; set; }
    public virtual IList<RoleClaimMapping> RoleClaimMappings { get; set; } = new List<RoleClaimMapping>();

    public virtual IList<UserRole> UserRoles { get; set; } = new List<UserRole>();
}
