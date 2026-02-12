using System;
using System.Collections.Generic;

namespace Lab2school.Models;

public partial class Personal
{
    public int PersonalId { get; set; }

    public string? Förnamn { get; set; }

    public string? Efternamn { get; set; }

    public string? Befattning { get; set; }

    public DateOnly? Anställningsdatum { get; set; }

    public int? Lön { get; set; }

    public virtual ICollection<Betyg> Betygs { get; set; } = new List<Betyg>();

    public virtual ICollection<Klass> Klasses { get; set; } = new List<Klass>();
}
