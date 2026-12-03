using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;
using System.Xml.Schema;

namespace Kliens;

internal static class XmlValidator
{
    internal static bool ValidateComp(XDocument document)
    {
        List<string> errors = new List<string>();
        XmlSchemaSet schemas = new();
        string schemaPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "XmlSchema", "comp.xsd");
        schemas.Add("", schemaPath);
        document.Validate(schemas, (sender, e) => { errors.Add(e.Message); });
        return errors.Count == 0;
    }
}
