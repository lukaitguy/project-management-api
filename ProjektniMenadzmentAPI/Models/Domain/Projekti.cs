using System;
using System.Collections.Generic;

namespace ProjektniMenadzmentAPI.Models.Domain;

public partial class Projekti
{
    public Guid Id { get; set; }

    public Guid KreiraoKorisnikId { get; set; }

    public string Naziv { get; set; } = null!;

    public string? Opis { get; set; }

    public decimal? Budzet { get; set; }

    public string Status { get; set; } = null!;

    public DateOnly? DatumPocetka { get; set; }

    public DateOnly? Rok { get; set; }

    public DateTime? DatumKreiranja { get; set; }

    public virtual ICollection<ClanProjektum> ClanProjekta { get; set; } = new List<ClanProjektum>();

    public virtual Korisnici KreiraoKorisnik { get; set; } = null!;

    public virtual ICollection<ProjekatResursi> ProjekatResursis { get; set; } = new List<ProjekatResursi>();

    public virtual ICollection<ProjekatZanrovi> ProjekatZanrovis { get; set; } = new List<ProjekatZanrovi>();

    public virtual ICollection<Zadaci> Zadacis { get; set; } = new List<Zadaci>();
}
