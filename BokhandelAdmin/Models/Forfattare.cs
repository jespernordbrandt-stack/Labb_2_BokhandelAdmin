using System;
using System.Collections.Generic;

namespace BokhandelAdmin.Models;

public partial class Forfattare
{
    public int Id { get; set; }

    public string Fornamn { get; set; } = null!;

    public string Efternamn { get; set; } = null!;

    public DateOnly Fodelsedatum { get; set; }

    public virtual ICollection<Bocker> Isbn13s { get; set; } = new List<Bocker>();
}
