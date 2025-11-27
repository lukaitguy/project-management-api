using System;
using System.Collections.Generic;

namespace ProjektniMenadzmentAPI.Models.Domain;

public partial class Zadaci
{
    public Guid Id { get; set; }

    public Guid ProjekatId { get; set; }

    public Guid? DodeljenKorisniku { get; set; }

    public Guid KreiraoKorisnik { get; set; }

    public string Naslov { get; set; } = null!;

    public string? Opis { get; set; }

    public string Status { get; set; } = null!;

    public string Prioritet { get; set; } = null!;

    public DateTime? Rok { get; set; }

    public DateTime? DatumKreiranja { get; set; }

    public virtual Korisnici? DodeljenKorisnikuNavigation { get; set; }

    public virtual ICollection<KomentariZadaci> KomentariZadacis { get; set; } = new List<KomentariZadaci>();

    public virtual Korisnici KreiraoKorisnikNavigation { get; set; } = null!;

    public virtual Projekti Projekat { get; set; } = null!;
}
