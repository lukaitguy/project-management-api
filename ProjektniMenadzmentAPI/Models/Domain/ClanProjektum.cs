using System;
using System.Collections.Generic;

namespace ProjektniMenadzmentAPI.Models.Domain;

public partial class ClanProjektum
{
    public Guid KorisnikId { get; set; }

    public Guid ProjekatId { get; set; }

    public string? Uloga { get; set; }

    public bool Aktivan { get; set; }

    public DateTime? DatumKreiranja { get; set; }

    public virtual Korisnici Korisnik { get; set; } = null!;

    public virtual Projekti Projekat { get; set; } = null!;
}
