using System;
using System.Collections.Generic;
using System.Text;

using GPMIDIConvert.Core.Domain.Storage;
using GPMIDIConvert.Core.Serialization;

namespace GPMIDIConvert.Tests;

public class GPToMIDITimeCalculationTests
{
    private GPToMIDITimeCalculator _calculator = null;

    [SetUp]
    public void SetUp()
    {
        _calculator = new GPToMIDITimeCalculator();
    }

    [TestCase("4/4", 480, 1920)]
    [TestCase("3/4", 480, 1440)]
    [TestCase("7/8", 480, 1680)]
    [TestCase("6/8", 480, 1440)]
    public void calculateTheMeasureTicks_ValidTimeSignatures_WhichReturnsExpectedTicks(string timeSignature, int tpqn, long expectedTicks)
    {
        long result = _calculator.CalculateMeasureTicks(timeSignature, tpqn);
        Assert.That(result, Is.EqualTo(expectedTicks));
    }

    [TestCase("4")]
    [TestCase("4/0")]
    [TestCase("-4/4")]
    [TestCase("abc/def")]
    public void calculateTheMeasureTicks_InvalidTimeSignature_ButThrowsFormatException(string badSignature)
    {
        Assert.Throws<FormatException>(() => _calculator.CalculateMeasureTicks(badSignature, 480));
    }

    [Test]
    public void calculateTheRhythmTicks_EighthTriplet_ReturnsTwoThirdsOfEighthNote_WhichReturns160Ticks()
    {
        var rhythm = new GPIFRhythm
        {
            NoteValue = "Eighth",
            PrimaryTuplet = new GPIFRhythmPrimaryTuplet {
                num = 3,
                den = 2
            }
        };

        long ticks = _calculator.CalculateRhythmTicks(rhythm, 480);
        Assert.That(ticks, Is.EqualTo(160));
    }

    [Test]
    public void calculateTheRhythmTicks_DottedQuarter_WhichReturns720Ticks()
    {
        var rhythm = new GPIFRhythm
        {
            NoteValue = "Quarter",
            AugmentationDot = new GPIFRhythmAugmentationDot {
                count = 1
            }
        };

        long ticks = _calculator.CalculateRhythmTicks(rhythm, 480);
        Assert.That(ticks, Is.EqualTo(720));
    }
}
