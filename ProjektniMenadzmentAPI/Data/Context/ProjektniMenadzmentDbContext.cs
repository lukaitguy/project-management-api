using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using ProjektniMenadzmentAPI.Models.Domain;

namespace ProjektniMenadzmentAPI.Data.Context;

public partial class ProjektniMenadzmentDbContext : DbContext
{
    public ProjektniMenadzmentDbContext()
    {
    }

    public ProjektniMenadzmentDbContext(DbContextOptions<ProjektniMenadzmentDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<ClanProjektum> ClanProjekta { get; set; }

    public virtual DbSet<KomentariZadaci> KomentariZadacis { get; set; }

    public virtual DbSet<Korisnici> Korisnicis { get; set; }

    public virtual DbSet<ProjekatResursi> ProjekatResursis { get; set; }

    public virtual DbSet<ProjekatZanrovi> ProjekatZanrovis { get; set; }

    public virtual DbSet<Projekti> Projektis { get; set; }

    public virtual DbSet<Resursi> Resursis { get; set; }

    public virtual DbSet<Zadaci> Zadacis { get; set; }

    public virtual DbSet<Zanrovi> Zanrovis { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlServer("Name=ConnectionStrings:ProjektniMenadzmentApp");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ClanProjektum>(entity =>
        {
            entity.HasKey(e => new { e.KorisnikId, e.ProjekatId }).HasName("Pk_ClanProjekta");

            entity.ToTable("Clan_Projekta");

            entity.Property(e => e.Aktivan).HasDefaultValue(true);
            entity.Property(e => e.DatumKreiranja)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Uloga).HasMaxLength(50);

            entity.HasOne(d => d.Korisnik).WithMany(p => p.ClanProjekta)
                .HasForeignKey(d => d.KorisnikId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("Fk_ClanProjekta_Korisnik");

            entity.HasOne(d => d.Projekat).WithMany(p => p.ClanProjekta)
                .HasForeignKey(d => d.ProjekatId)
                .HasConstraintName("Fk_ClanProjekta_Projekat");
        });

        modelBuilder.Entity<KomentariZadaci>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Komentar__3214EC07146FCF8F");

            entity.ToTable("Komentari_Zadaci");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.DatumKreiranja)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Sadrzaj).HasMaxLength(100);

            entity.HasOne(d => d.Korisnik).WithMany(p => p.KomentariZadacis)
                .HasForeignKey(d => d.KorisnikId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("Fk_KomentarKorisnik");

            entity.HasOne(d => d.Zadatak).WithMany(p => p.KomentariZadacis)
                .HasForeignKey(d => d.ZadatakId)
                .HasConstraintName("Fk_KomentarZadatak");
        });

        modelBuilder.Entity<Korisnici>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Korisnic__3214EC0784B191AD");

            entity.ToTable("Korisnici");

            entity.HasIndex(e => e.Email, "UQ__Korisnic__A9D1053495EDC6A3").IsUnique();

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.DatumKreiranja)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Email).HasMaxLength(50);
            entity.Property(e => e.Ime).HasMaxLength(50);
            entity.Property(e => e.Prezime).HasMaxLength(50);
            entity.Property(e => e.Telefon).HasMaxLength(20);
        });

        modelBuilder.Entity<ProjekatResursi>(entity =>
        {
            entity.HasKey(e => new { e.ProjekatId, e.ResursId }).HasName("Pk_ProjekatResurs");

            entity.ToTable("Projekat_Resursi");

            entity.Property(e => e.DatumKreiranja)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Kolicina).HasDefaultValue(1);
            entity.Property(e => e.Napomena).HasMaxLength(250);

            entity.HasOne(d => d.Projekat).WithMany(p => p.ProjekatResursis)
                .HasForeignKey(d => d.ProjekatId)
                .HasConstraintName("Fk_ProjekatResurs_Projekat");

            entity.HasOne(d => d.Resurs).WithMany(p => p.ProjekatResursis)
                .HasForeignKey(d => d.ResursId)
                .HasConstraintName("Fk_ProjekatResurs_Resurs");
        });

        modelBuilder.Entity<ProjekatZanrovi>(entity =>
        {
            entity.HasKey(e => new { e.ProjekatId, e.ZanrId }).HasName("Pk_ProjekatZanr");

            entity.ToTable("Projekat_Zanrovi");

            entity.Property(e => e.DatumKreiranja)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.HasOne(d => d.Projekat).WithMany(p => p.ProjekatZanrovis)
                .HasForeignKey(d => d.ProjekatId)
                .HasConstraintName("Fk_ProjekatZanr_Projekat");

            entity.HasOne(d => d.Zanr).WithMany(p => p.ProjekatZanrovis)
                .HasForeignKey(d => d.ZanrId)
                .HasConstraintName("Fk_ProjekatZanr_Zanr");
        });

        modelBuilder.Entity<Projekti>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Projekti__3214EC07F73E8835");

            entity.ToTable("Projekti");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Budzet).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.DatumKreiranja)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Naziv).HasMaxLength(50);
            entity.Property(e => e.Opis).HasMaxLength(250);
            entity.Property(e => e.Status).HasMaxLength(50);

            entity.HasOne(d => d.KreiraoKorisnik).WithMany(p => p.Projektis)
                .HasForeignKey(d => d.KreiraoKorisnikId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("Fk_Projekti_KreiraoKorisnik");
        });

        modelBuilder.Entity<Resursi>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Resursi__3214EC077A637778");

            entity.ToTable("Resursi");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Cena).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.DatumKreiranja)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Naziv).HasMaxLength(50);
            entity.Property(e => e.Opis).HasMaxLength(100);
            entity.Property(e => e.Tip).HasMaxLength(50);
        });

        modelBuilder.Entity<Zadaci>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Zadaci__3214EC074AD279C7");

            entity.ToTable("Zadaci");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.DatumKreiranja)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Naslov).HasMaxLength(50);
            entity.Property(e => e.Opis).HasMaxLength(150);
            entity.Property(e => e.Prioritet).HasMaxLength(50);
            entity.Property(e => e.Rok).HasColumnType("datetime");
            entity.Property(e => e.Status).HasMaxLength(50);

            entity.HasOne(d => d.DodeljenKorisnikuNavigation).WithMany(p => p.ZadaciDodeljenKorisnikuNavigations)
                .HasForeignKey(d => d.DodeljenKorisniku)
                .HasConstraintName("Fk_Zadaci_DodeljenKorisniku");

            entity.HasOne(d => d.KreiraoKorisnikNavigation).WithMany(p => p.ZadaciKreiraoKorisnikNavigations)
                .HasForeignKey(d => d.KreiraoKorisnik)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("Fk_Zadaci_KreiraoKorisnik");

            entity.HasOne(d => d.Projekat).WithMany(p => p.Zadacis)
                .HasForeignKey(d => d.ProjekatId)
                .HasConstraintName("Fk_Zadaci_Projekat");
        });

        modelBuilder.Entity<Zanrovi>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Zanrovi__3214EC076AA91AAB");

            entity.ToTable("Zanrovi");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.DatumKreiranja)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Naziv).HasMaxLength(50);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
