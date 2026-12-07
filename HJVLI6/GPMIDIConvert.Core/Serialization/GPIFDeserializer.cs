using System;
using System.Collections.Generic;
using System.Text;
using System.Xml;
using System.Xml.Serialization;

namespace GPMIDIConvert.Core.Serialization;

public class GPIFDeserializer
{

    /// <summary>
    /// A Guitar Pro fájlban lévő score.gpif XML-tartalmának deszerializálásáért végzi,
    /// amely az XML-szöveget erősen típusos <see cref="GPIF"/> objektummodellé alakítja.
    /// 
    /// 1. stringReader a XML-szöveget becsomagolja egy StringReader példányba, 
    /// így az úgy viselkedik, mint egy karakterfolyam
    /// 
    /// 2. XmlReader elemzi az XML Struktúrát
    /// 
    /// 3. Deserializer beolvassa az XML tartalmát az xmlReader-en keresztül, 
    /// és felépíti belőle a célzott objektumot, 
    /// amelyet a serializer config meghatároz.
    /// </summary>
    private static readonly XmlSerializer serializer = new(typeof(GPIF));

    public GPIF Deserialize(string xmlContent)
    {
        if (xmlContent == null)
        {
            throw new ArgumentNullException("XML is somehow empty");
        }

        try
        {
            using var stringReader = new StringReader(xmlContent);
            using var xmlReader = XmlReader.Create(stringReader);

            object? result = serializer.Deserialize(xmlReader);

            if (result is not GPIF gpif)
            {
                throw new InvalidDataException("Deserialization somehow returned null.");
            }

            return gpif;
        }
        catch (InvalidOperationException e)
        {
            throw new InvalidDataException("Failed to deserialize GPIF XML content.", e);
        }
        catch (XmlException e)
        {
            throw new InvalidDataException("The GPIF file contains unfinished XML.", e);
        }
    }
}

/*
 * FORRÁSOK:
 * 1. Az XML-nek szerializációja:
 * https://csharptutorial.hu/docs/hellovilag-hellocsharp/9-fajl-es-konyvtar-kezeles/xml-szerializacio/
 * https://csharptutorial.hu/docs/hellovilag-hellocsharp/12-modern-alkalmazasfejlesztes/halado-xml-szerializacio/
 * https://www.youtube.com/watch?v=sE3dUxpEvNg (Serialize XML C# | Deserialize XML C# [XML Parser C#] - XML to Object C# - List to XML C#)
 * https://www.youtube.com/watch?v=NWDO8qveFp4 (How to serialize and deserialize C# object to XML Format |XML Serialization/Deserialization | HCoder)
 */
