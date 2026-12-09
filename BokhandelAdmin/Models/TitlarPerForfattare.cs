using System;
using System.Collections.Generic;

namespace BokhandelAdmin.Models;

public partial class TitlarPerForfattare
{
    public string Namn { get; set; } = null!;

    public int? Alder { get; set; }

    public int? Titlar { get; set; }

    public decimal Lagervarde { get; set; }
}
