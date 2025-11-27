using System;
using System.Collections.Generic;

namespace ProjektniMenadzmentAPI.Models.Domain;

public partial class ProjekatResursi
{
    public Guid ProjekatId { get; set; }

    public Guid ResursId { get; set; }

    public int Kolicina { get; set; }

    public string? Napomena { get; set; }

    public DateOnly? PeriodOd { get; set; }

    public DateOnly? PeriodDo { get; set; }

    public DateTime? DatumKreiranja { get; set; }

    public virtual Projekti Projekat { get; set; } = null!;

    public virtual Resursi Resurs { get; set; } = null!;
}
