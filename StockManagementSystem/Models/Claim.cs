using System;
using System.Collections.Generic;

namespace StockManagementSystem.Models;

public partial class Claim
{
    public int Id { get; set; }

    public string? Name { get; set; }

    public string? Description { get; set; }

    public bool? IsActive { get; set; }
    public DateTime LastUpdated { get; set; }
    public string? LastUpdatedBy { get; set; }

    public virtual IList<RoleClaimMapping> RoleClaimMappings { get; set; } = new List<RoleClaimMapping>();//
}