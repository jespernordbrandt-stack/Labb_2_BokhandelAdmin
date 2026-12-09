using System;
using System.Collections.Generic;

namespace BokhandelAdmin.Models;

public partial class Kunder
{
    public int KundId { get; set; }

    public string Fornamn { get; set; } = null!;

    public string Efternamn { get; set; } = null!;

    public string? Email { get; set; }

    public string? Telefon { get; set; }

    public virtual ICollection<Ordrar> Ordrars { get; set; } = new List<Ordrar>();
}
