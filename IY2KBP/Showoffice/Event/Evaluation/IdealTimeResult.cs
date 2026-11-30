using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using System.Xml.Linq;

namespace Event.Evaluation;

public class IdealTimeResult : EvaluationResult
{
    [DisplayName("eltérés")]
    public double IdealTime { get; set; }

    public override XElement ExportResult()
    {
        return new XElement("result",
            new XElement(nameof(Time), Time),
            new XElement(nameof(FaultPoints), FaultPoints),
            new XElement(nameof(IdealTime), IdealTime)
        );
    }
}
