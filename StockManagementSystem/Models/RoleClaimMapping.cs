using System;
using System.Collections.Generic;

namespace StockManagementSystem.Models;

public partial class RoleClaimMapping
{
    public int Id { get; set; }

    public int? RoleId { get; set; }

    public int? ClaimId { get; set; }

    public bool? IsActive { get; set; }

    public virtual Claim? Claim { get; set; }

    public virtual Role? Role { get; set; }
    public string? ClaimName { get; set; }
}
