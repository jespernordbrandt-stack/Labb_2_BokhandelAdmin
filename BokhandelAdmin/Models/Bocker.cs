using System;
using System.Collections.Generic;

namespace BokhandelAdmin.Models;

public partial class Bocker
{
    public string Isbn13 { get; set; } = null!;

    public string Titel { get; set; } = null!;

    public string Sprak { get; set; } = null!;

    public decimal Pris { get; set; }

    public DateOnly? Utgivningsdatum { get; set; }

    public int? AntalSidor { get; set; }

    public int ForlagId { get; set; }

    public int KategoriId { get; set; }

    public virtual Forlag Forlag { get; set; } = null!;

    public virtual Kategorier Kategori { get; set; } = null!;

    public virtual ICollection<LagerSaldo> LagerSaldos { get; set; } = new List<LagerSaldo>();

    public virtual ICollection<Orderrader> Orderraders { get; set; } = new List<Orderrader>();

    public virtual ICollection<Forfattare> Forfattares { get; set; } = new List<Forfattare>();
}
