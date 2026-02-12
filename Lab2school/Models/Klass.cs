using System;
using System.Collections.Generic;

namespace Lab2school.Models;

public partial class Klass
{
    public int KlassId { get; set; }

    public string? Klassnamn { get; set; }

    public int? AnsvarigLärareId { get; set; }

    public virtual Personal? AnsvarigLärare { get; set; }

    public virtual ICollection<Student> Students { get; set; } = new List<Student>();
}
