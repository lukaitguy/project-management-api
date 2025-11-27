using System;
using System.Collections.Generic;

namespace ProjektniMenadzmentAPI.Models.Domain;

public partial class KomentariZadaci
{
    public Guid Id { get; set; }

    public Guid ZadatakId { get; set; }

    public Guid KorisnikId { get; set; }

    public string Sadrzaj { get; set; } = null!;

    public DateTime? DatumKreiranja { get; set; }

    public virtual Korisnici Korisnik { get; set; } = null!;

    public virtual Zadaci Zadatak { get; set; } = null!;
}
