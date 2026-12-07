using System;
using System.Collections.Generic;
using System.Text;

using GPMIDIConvert.Core.Serialization;

namespace GPMIDIConvert.Tests;

public class GPIFDeserializerTests
{
    private GPIFDeserializer _deserializer = null!;

    [SetUp]
    public void SetUp()
    {
        _deserializer = new GPIFDeserializer();
    }

    [Test]
    public void deserialize_NullXml_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => _deserializer.Deserialize(null!));
    }

    [Test]
    public void deserialize_AUnclosedXml_ThrowsInvalidDataException()
    {
        string brokenXml = "<GPIF><Score><Title>Unclosed";
        Assert.Throws<InvalidDataException>(() => _deserializer.Deserialize(brokenXml));
    }

    [Test]
    public void deserialize_TheMinimalValidGpif_WhichPopulatesVersionAndScore()
    {
        string validXml = """
            <?xml version="1.0" encoding="utf-8"?>
            <GPIF>
              <GPVersion>8.1.5</GPVersion>
              <Score>
                <Title><![CDATA[Tornado of Souls]]></Title>
              </Score>
            </GPIF>
            """;

        GPIF result = _deserializer.Deserialize(validXml);

        Assert.That(result.GPVersion, Is.EqualTo("8.1.5"));
        Assert.That(result.Score.Title, Is.EqualTo("Tornado of Souls"));
    }
}
