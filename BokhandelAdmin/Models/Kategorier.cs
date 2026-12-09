using System;
using System.Collections.Generic;

namespace BokhandelAdmin.Models;

public partial class Kategorier
{
    public int KategoriId { get; set; }

    public string KategoriNamn { get; set; } = null!;

    public virtual ICollection<Bocker> Bockers { get; set; } = new List<Bocker>();
}
