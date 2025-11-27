using System;
using System.Collections.Generic;

namespace ProjektniMenadzmentAPI.Models.Domain;

public partial class Korisnici
{
    public Guid Id { get; set; }

    public string Ime { get; set; } = null!;

    public string Prezime { get; set; } = null!;

    public string Telefon { get; set; } = null!;

    public string Email { get; set; } = null!;

    public Guid IdentityUserId { get; set; }

    public DateTime? DatumKreiranja { get; set; }

    public virtual ICollection<ClanProjektum> ClanProjekta { get; set; } = new List<ClanProjektum>();

    public virtual ICollection<KomentariZadaci> KomentariZadacis { get; set; } = new List<KomentariZadaci>();

    public virtual ICollection<Projekti> Projektis { get; set; } = new List<Projekti>();

    public virtual ICollection<Zadaci> ZadaciDodeljenKorisnikuNavigations { get; set; } = new List<Zadaci>();

    public virtual ICollection<Zadaci> ZadaciKreiraoKorisnikNavigations { get; set; } = new List<Zadaci>();
}
