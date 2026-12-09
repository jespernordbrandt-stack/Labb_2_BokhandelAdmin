using System;
using System.Collections.Generic;

namespace BokhandelAdmin.Models;

public partial class KundStatistik
{
    public int KundId { get; set; }

    public string Kund { get; set; } = null!;

    public int? AntalOrder { get; set; }

    public decimal? TotaltHandlat { get; set; }
}
