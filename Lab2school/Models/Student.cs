using System;
using System.Collections.Generic;

namespace Lab2school.Models;

public partial class Student
{
    public int StudentId { get; set; }

    public string? Förnamn { get; set; }

    public string? Efternamn { get; set; }

    public string? Personnummer { get; set; }

    public int? KlassId { get; set; }

    public virtual ICollection<Betyg> Betygs { get; set; } = new List<Betyg>();

    public virtual Klass? Klass { get; set; }
}
