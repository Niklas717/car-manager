using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace CarManager.Models;

public partial class CarManagerContext : DbContext
{
    public CarManagerContext(DbContextOptions<CarManagerContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Fahrzeug> Fahrzeugs { get; set; }

    public virtual DbSet<Halter> Halters { get; set; }

    public virtual DbSet<Hersteller> Herstellers { get; set; }

    public virtual DbSet<Kraftstoffart> Kraftstoffarts { get; set; }

    public virtual DbSet<Modell> Modells { get; set; }

    public virtual DbSet<Tankfuellung> Tankfuellungs { get; set; }

    public virtual DbSet<Wartung> Wartungs { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Fahrzeug>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("fahrzeug");

            entity.HasIndex(e => e.Fahrgestellnummer, "fahrgestellnummer").IsUnique();

            entity.HasIndex(e => e.HalterId, "fk_fahrzeug_halter");

            entity.HasIndex(e => e.ModellId, "fk_fahrzeug_modell");

            entity.Property(e => e.Id)
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.Erstzulassung)
                .HasDefaultValueSql("'NULL'")
                .HasColumnType("date")
                .HasColumnName("erstzulassung");
            entity.Property(e => e.Fahrgestellnummer)
                .HasMaxLength(17)
                .IsFixedLength()
                .HasColumnName("fahrgestellnummer");
            entity.Property(e => e.HalterId)
                .HasColumnType("int(11)")
                .HasColumnName("halter_id");
            entity.Property(e => e.Kennzeichen)
                .HasMaxLength(15)
                .HasDefaultValueSql("'NULL'")
                .HasColumnName("kennzeichen");
            entity.Property(e => e.ModellId)
                .HasColumnType("int(11)")
                .HasColumnName("modell_id");

            entity.HasOne(d => d.Halter).WithMany(p => p.Fahrzeugs)
                .HasForeignKey(d => d.HalterId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_fahrzeug_halter");

            entity.HasOne(d => d.Modell).WithMany(p => p.Fahrzeugs)
                .HasForeignKey(d => d.ModellId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_fahrzeug_modell");
        });

        modelBuilder.Entity<Halter>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("halter");

            entity.Property(e => e.Id)
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.Adresse)
                .HasMaxLength(255)
                .HasDefaultValueSql("'NULL'")
                .HasColumnName("adresse");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
        });

        modelBuilder.Entity<Hersteller>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("hersteller");

            entity.HasIndex(e => e.Name, "name").IsUnique();

            entity.Property(e => e.Id)
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
        });

        modelBuilder.Entity<Kraftstoffart>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("kraftstoffart");

            entity.HasIndex(e => e.Name, "name").IsUnique();

            entity.Property(e => e.Id)
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasColumnName("name");
        });

        modelBuilder.Entity<Modell>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("modell");

            entity.HasIndex(e => new { e.HerstellerId, e.Name }, "uq_modell_hersteller_name").IsUnique();

            entity.Property(e => e.Id)
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.HerstellerId)
                .HasColumnType("int(11)")
                .HasColumnName("hersteller_id");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");

            entity.HasOne(d => d.Hersteller).WithMany(p => p.Modells)
                .HasForeignKey(d => d.HerstellerId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_modell_hersteller");
        });

        modelBuilder.Entity<Tankfuellung>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("tankfuellung");

            entity.HasIndex(e => e.FahrzeugId, "fk_tankfuellung_fahrzeug");

            entity.HasIndex(e => e.KraftstoffartId, "fk_tankfuellung_kraftstoffart");

            entity.Property(e => e.Id)
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.Datum)
                .HasColumnType("date")
                .HasColumnName("datum");
            entity.Property(e => e.FahrzeugId)
                .HasColumnType("int(11)")
                .HasColumnName("fahrzeug_id");
            entity.Property(e => e.Kilometerstand)
                .HasColumnType("int(11)")
                .HasColumnName("kilometerstand");
            entity.Property(e => e.KraftstoffartId)
                .HasColumnType("int(11)")
                .HasColumnName("kraftstoffart_id");
            entity.Property(e => e.Liter)
                .HasPrecision(6)
                .HasColumnName("liter");
            entity.Property(e => e.Preis)
                .HasPrecision(10)
                .HasColumnName("preis");

            entity.HasOne(d => d.Fahrzeug).WithMany(p => p.Tankfuellungs)
                .HasForeignKey(d => d.FahrzeugId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_tankfuellung_fahrzeug");

            entity.HasOne(d => d.Kraftstoffart).WithMany(p => p.Tankfuellungs)
                .HasForeignKey(d => d.KraftstoffartId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_tankfuellung_kraftstoffart");
        });

        modelBuilder.Entity<Wartung>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("wartung");

            entity.HasIndex(e => e.FahrzeugId, "fk_wartung_fahrzeug");

            entity.Property(e => e.Id)
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.Beschreibung)
                .HasMaxLength(500)
                .HasColumnName("beschreibung");
            entity.Property(e => e.Datum)
                .HasColumnType("date")
                .HasColumnName("datum");
            entity.Property(e => e.FahrzeugId)
                .HasColumnType("int(11)")
                .HasColumnName("fahrzeug_id");
            entity.Property(e => e.Kilometerstand)
                .HasColumnType("int(11)")
                .HasColumnName("kilometerstand");
            entity.Property(e => e.Preis)
                .HasPrecision(10)
                .HasColumnName("preis");

            entity.HasOne(d => d.Fahrzeug).WithMany(p => p.Wartungs)
                .HasForeignKey(d => d.FahrzeugId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_wartung_fahrzeug");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
