using System;
using System.Collections.Generic;

namespace BokhandelAdmin.Models;

public partial class LagerSaldo
{
    public int ButikId { get; set; }

    public string Isbn13 { get; set; } = null!;

    public int Antal { get; set; }

    public virtual Butiker Butik { get; set; } = null!;

    public virtual Bocker Isbn13Navigation { get; set; } = null!;
}
