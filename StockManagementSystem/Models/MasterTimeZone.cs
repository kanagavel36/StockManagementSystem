using System;
using System.Collections.Generic;

namespace StockManagementSystem.Models;

public partial class MasterTimeZone
{
    public int Id { get; set; }

    public string? Timezone { get; set; }

    public string? Country { get; set; }
}
