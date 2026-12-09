using System;
using System.Collections.Generic;

namespace BokhandelAdmin.Models;

public partial class Butiker
{
    public int ButikId { get; set; }

    public string ButiksNamn { get; set; } = null!;

    public string? Adress { get; set; }

    public string? Postnummer { get; set; }

    public string? Stad { get; set; }

    public virtual ICollection<LagerSaldo> LagerSaldos { get; set; } = new List<LagerSaldo>();
}
