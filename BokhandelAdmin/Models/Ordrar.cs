using System;
using System.Collections.Generic;

namespace BokhandelAdmin.Models;

public partial class Ordrar
{
    public int OrderId { get; set; }

    public int KundId { get; set; }

    public DateTime? OrderDatum { get; set; }

    public virtual Kunder Kund { get; set; } = null!;

    public virtual ICollection<Orderrader> Orderraders { get; set; } = new List<Orderrader>();
}
