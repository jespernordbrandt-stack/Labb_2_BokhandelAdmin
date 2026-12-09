using System;
using System.Collections.Generic;

namespace BokhandelAdmin.Models;

public partial class Orderrader
{
    public int OrderId { get; set; }

    public string Isbn13 { get; set; } = null!;

    public int Antal { get; set; }

    public decimal PrisVidKop { get; set; }

    public virtual Bocker Isbn13Navigation { get; set; } = null!;

    public virtual Ordrar Order { get; set; } = null!;
}
