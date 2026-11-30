using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using System.Xml.Linq;

namespace Event.Evaluation;

public abstract class EvaluationResult
{
    [DisplayName("Idő")]
    public double Time { get; set; }
    [DisplayName("Hiba")]
    public double FaultPoints { get; set; }
    public abstract XElement ExportResult();
}
