using System;
using System.Collections.Generic;

namespace BokhandelAdmin.Models;

public partial class Forlag
{
    public int ForlagId { get; set; }

    public string Namn { get; set; } = null!;

    public string? Land { get; set; }

    public virtual ICollection<Bocker> Bockers { get; set; } = new List<Bocker>();
}
