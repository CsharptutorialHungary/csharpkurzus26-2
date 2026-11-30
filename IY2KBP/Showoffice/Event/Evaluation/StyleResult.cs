using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Net.Http.Headers;
using System.Text;
using System.Xml.Linq;

namespace Event.Evaluation;

public class StyleResult : EvaluationResult
{
    [DisplayName("stílus")]
    public double Style { get; set; }
    [DisplayName("levonás")]
    public double StyleDeduction { get; set; }
    [DisplayName("Összes")]
    public double FinalStyle => Style - StyleDeduction;

    public override XElement ExportResult()
    {
        return new XElement("result", 
            new XElement(nameof(Time), Time),
            new XElement(nameof(FaultPoints), FaultPoints),
            new XElement(nameof(Style), Style),
            new XElement(nameof(StyleDeduction), StyleDeduction),
            new XElement(nameof(FinalStyle), FinalStyle)
        );
    }
}
