using System;
using System.Collections.Generic;

namespace ProjektniMenadzmentAPI.Models.Domain;

public partial class ProjekatZanrovi
{
    public Guid ProjekatId { get; set; }

    public Guid ZanrId { get; set; }

    public DateTime? DatumKreiranja { get; set; }

    public virtual Projekti Projekat { get; set; } = null!;

    public virtual Zanrovi Zanr { get; set; } = null!;
}
