using System;
using System.Collections.Generic;

namespace Lab2school.Models;

public partial class Betyg
{
    public int BetygId { get; set; }

    public string? Betygsvärde { get; set; }

    public DateOnly? Datum { get; set; }

    public int? StudentId { get; set; }

    public int? KursId { get; set; }

    public int? PersonalId { get; set; }

    public virtual Kurs? Kurs { get; set; }

    public virtual Personal? Personal { get; set; }

    public virtual Student? Student { get; set; }
}
