using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace BokhandelAdmin.Models;

public partial class BokhandelContext : DbContext
{
    public BokhandelContext()
    {
    }

    public BokhandelContext(DbContextOptions<BokhandelContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Bocker> Bockers { get; set; }

    public virtual DbSet<Butiker> Butikers { get; set; }

    public virtual DbSet<Forfattare> Forfattares { get; set; }

    public virtual DbSet<Forlag> Forlags { get; set; }

    public virtual DbSet<Kategorier> Kategoriers { get; set; }

    public virtual DbSet<KundStatistik> KundStatistiks { get; set; }

    public virtual DbSet<Kunder> Kunders { get; set; }

    public virtual DbSet<LagerSaldo> LagerSaldos { get; set; }

    public virtual DbSet<Orderrader> Orderraders { get; set; }

    public virtual DbSet<Ordrar> Ordrars { get; set; }

    public virtual DbSet<TitlarPerForfattare> TitlarPerForfattares { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=localhost;Database=BokhandelDB;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Bocker>(entity =>
        {
            entity.HasKey(e => e.Isbn13).HasName("PK__Bocker__3BF79E036C6FE090");

            entity.ToTable("Bocker");

            entity.Property(e => e.Isbn13)
                .HasMaxLength(13)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("ISBN13");
            entity.Property(e => e.ForlagId).HasColumnName("ForlagID");
            entity.Property(e => e.KategoriId).HasColumnName("KategoriID");
            entity.Property(e => e.Pris).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.Sprak).HasMaxLength(50);
            entity.Property(e => e.Titel).HasMaxLength(200);

            entity.HasOne(d => d.Forlag).WithMany(p => p.Bockers)
                .HasForeignKey(d => d.ForlagId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Bocker__ForlagID__5165187F");

            entity.HasOne(d => d.Kategori).WithMany(p => p.Bockers)
                .HasForeignKey(d => d.KategoriId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Bocker__Kategori__52593CB8");

            entity.HasMany(d => d.Forfattares).WithMany(p => p.Isbn13s)
                .UsingEntity<Dictionary<string, object>>(
                    "BokForfattare",
                    r => r.HasOne<Forfattare>().WithMany()
                        .HasForeignKey("ForfattareId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__BokForfat__Forfa__5629CD9C"),
                    l => l.HasOne<Bocker>().WithMany()
                        .HasForeignKey("Isbn13")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__BokForfat__ISBN1__5535A963"),
                    j =>
                    {
                        j.HasKey("Isbn13", "ForfattareId").HasName("PK__BokForfa__1F03DF76C0C409AC");
                        j.ToTable("BokForfattare");
                        j.IndexerProperty<string>("Isbn13")
                            .HasMaxLength(13)
                            .IsUnicode(false)
                            .IsFixedLength()
                            .HasColumnName("ISBN13");
                        j.IndexerProperty<int>("ForfattareId").HasColumnName("ForfattareID");
                    });
        });

        modelBuilder.Entity<Butiker>(entity =>
        {
            entity.HasKey(e => e.ButikId).HasName("PK__Butiker__B5D66BFAEA8B099B");

            entity.ToTable("Butiker");

            entity.Property(e => e.ButikId).HasColumnName("ButikID");
            entity.Property(e => e.Adress).HasMaxLength(100);
            entity.Property(e => e.ButiksNamn).HasMaxLength(100);
            entity.Property(e => e.Postnummer)
                .HasMaxLength(5)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Stad).HasMaxLength(50);
        });

        modelBuilder.Entity<Forfattare>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Forfatta__3214EC27217E0A55");

            entity.ToTable("Forfattare");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Efternamn).HasMaxLength(50);
            entity.Property(e => e.Fornamn).HasMaxLength(50);
        });

        modelBuilder.Entity<Forlag>(entity =>
        {
            entity.HasKey(e => e.ForlagId).HasName("PK__Forlag__07B04BC8429D35F3");

            entity.ToTable("Forlag");

            entity.Property(e => e.ForlagId).HasColumnName("ForlagID");
            entity.Property(e => e.Land).HasMaxLength(50);
            entity.Property(e => e.Namn).HasMaxLength(100);
        });

        modelBuilder.Entity<Kategorier>(entity =>
        {
            entity.HasKey(e => e.KategoriId).HasName("PK__Kategori__1782CC92D2BFFD13");

            entity.ToTable("Kategorier");

            entity.HasIndex(e => e.KategoriNamn, "UQ__Kategori__CA6EAC6EED014EF5").IsUnique();

            entity.Property(e => e.KategoriId).HasColumnName("KategoriID");
            entity.Property(e => e.KategoriNamn).HasMaxLength(50);
        });

        modelBuilder.Entity<KundStatistik>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("KundStatistik");

            entity.Property(e => e.Kund).HasMaxLength(101);
            entity.Property(e => e.KundId).HasColumnName("KundID");
            entity.Property(e => e.TotaltHandlat).HasColumnType("decimal(38, 2)");
        });

        modelBuilder.Entity<Kunder>(entity =>
        {
            entity.HasKey(e => e.KundId).HasName("PK__Kunder__F2B5DEAC9BA4F496");

            entity.ToTable("Kunder");

            entity.HasIndex(e => e.Email, "UQ__Kunder__A9D10534017FFCEE").IsUnique();

            entity.Property(e => e.KundId).HasColumnName("KundID");
            entity.Property(e => e.Efternamn).HasMaxLength(50);
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.Fornamn).HasMaxLength(50);
            entity.Property(e => e.Telefon).HasMaxLength(20);
        });

        modelBuilder.Entity<LagerSaldo>(entity =>
        {
            entity.HasKey(e => new { e.ButikId, e.Isbn13 }).HasName("PK__LagerSal__9669121A68891951");

            entity.ToTable("LagerSaldo");

            entity.Property(e => e.ButikId).HasColumnName("ButikID");
            entity.Property(e => e.Isbn13)
                .HasMaxLength(13)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("ISBN13");

            entity.HasOne(d => d.Butik).WithMany(p => p.LagerSaldos)
                .HasForeignKey(d => d.ButikId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__LagerSald__Butik__5BE2A6F2");

            entity.HasOne(d => d.Isbn13Navigation).WithMany(p => p.LagerSaldos)
                .HasForeignKey(d => d.Isbn13)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__LagerSald__ISBN1__5CD6CB2B");
        });

        modelBuilder.Entity<Orderrader>(entity =>
        {
            entity.HasKey(e => new { e.OrderId, e.Isbn13 }).HasName("PK__Orderrad__E02F224F8ECD4846");

            entity.ToTable("Orderrader");

            entity.Property(e => e.OrderId).HasColumnName("OrderID");
            entity.Property(e => e.Isbn13)
                .HasMaxLength(13)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("ISBN13");
            entity.Property(e => e.PrisVidKop).HasColumnType("decimal(10, 2)");

            entity.HasOne(d => d.Isbn13Navigation).WithMany(p => p.Orderraders)
                .HasForeignKey(d => d.Isbn13)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Orderrade__ISBN1__68487DD7");

            entity.HasOne(d => d.Order).WithMany(p => p.Orderraders)
                .HasForeignKey(d => d.OrderId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Orderrade__Order__6754599E");
        });

        modelBuilder.Entity<Ordrar>(entity =>
        {
            entity.HasKey(e => e.OrderId).HasName("PK__Ordrar__C3905BAFB049B92E");

            entity.ToTable("Ordrar");

            entity.Property(e => e.OrderId).HasColumnName("OrderID");
            entity.Property(e => e.KundId).HasColumnName("KundID");
            entity.Property(e => e.OrderDatum)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.HasOne(d => d.Kund).WithMany(p => p.Ordrars)
                .HasForeignKey(d => d.KundId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Ordrar__KundID__6383C8BA");
        });

        modelBuilder.Entity<TitlarPerForfattare>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("TitlarPerForfattare");

            entity.Property(e => e.Lagervarde).HasColumnType("decimal(38, 2)");
            entity.Property(e => e.Namn).HasMaxLength(101);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder); 
}
