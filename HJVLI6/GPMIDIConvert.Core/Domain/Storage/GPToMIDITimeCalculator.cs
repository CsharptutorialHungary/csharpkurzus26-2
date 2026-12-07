using System;
using System.Collections.Generic;
using System.Text;

using GPMIDIConvert.Core.Domain.Storage.Interfaces;
using GPMIDIConvert.Core.Serialization;

namespace GPMIDIConvert.Core.Domain.Storage;

/// <summary>
/// GPToMIDITimeCalculator osztály a Guitar Pro ütemmutatások és ritmusértékeket MIDI tickekké átszámítja
/// 
/// </summary>
public class GPToMIDITimeCalculator : ITimingCalculator
{

    private static readonly Dictionary<string, double> NoteFractionTypes = new()
    {
        ["Whole"] = 4.0,
        ["Half"] = 2.0,
        ["Quarter"] = 1.0,
        ["Eighth"] = 0.5,
        ["16th"] = 0.25,
        ["32nd"] = 0.125,
        ["64th"] = 0.0625
    };

    /// <summary>
    /// CalculateMeasureTicks kiszámítja egy teljes ütem hosszát MIDI tickben a megadott ütemmutató és a negyedhangonkénti tickfelbontás alapján.
    /// 1. timeSignature - Az ütemmutató szöveges formában:
    /// pl. "4/4", "6/8"
    /// 
    /// 
    /// 2. ticksperquarternote - Ez a egyik legfontosabb adattag MIDI fájlok írásában.
    /// Egy negyedhanghoz tartozó MIDI tickek száma
    /// 
    /// Végül visszaadja az ütem teljes hossza MIDI tickben.
    /// </summary>
    public long CalculateMeasureTicks(string timeSignature, int ticksperquarternote)
    {

        string[] parts = timeSignature.Split('/');
        if (parts.Length != 2 ||
            !int.TryParse(parts[0], out int numerator) ||
            !int.TryParse(parts[1], out int denominator) ||
            numerator <= 0 ||
            denominator <= 0)
        {
            throw new FormatException($"Invalid time signature format: '{timeSignature}'.");
        }

        double beatsInQuarterNotes = numerator * (4.0 / denominator);
        return (long)(beatsInQuarterNotes * ticksperquarternote);
    }
    /// <summary>
    /// CalculateRhythmTicks kiszámítja egy GPIFRhythm ritmusobjektum tényleges hosszát MIDI tickben,
    /// figyelembe véve az alaphangértéket, a pontozást (vagyis az AugmentationDot adattagot) 
    /// és a szabálytalan osztást (PrimaryTuple-t).
    /// 
    /// 1. rhythm: A ritmusadatokat tartalmazó GPIFRhythm példány.
    /// 2. ticksperquarternote
    /// 
    /// 3. rhythm.NoteValue tartalmazza a szükséges negyedhang-arányt, amit lekérdez a
    /// NoteFractionTypes szótárból
    /// <returns>A kiszámított ritmushossz MIDI tickben.</returns>
    /// </summary>
    public long CalculateRhythmTicks(GPIFRhythm rhythm, int ticksperquarternote)
    {
        double currentFraction = 1.0;

        if (rhythm != null && rhythm.NoteValue != null)
        {
            if (NoteFractionTypes.TryGetValue(rhythm.NoteValue, out double foundFraction))
            {
                currentFraction = foundFraction;
            }
        }

        double duration = currentFraction * ticksperquarternote;

        if (rhythm?.AugmentationDot != null)
        {
            double multiplier = 1.0 - Math.Pow(0.5, rhythm.AugmentationDot.count);
            duration += duration * multiplier;
        }

        if (rhythm?.PrimaryTuplet != null && rhythm.PrimaryTuplet.num > 0)
        {
            duration = (duration * rhythm.PrimaryTuplet.den) / rhythm.PrimaryTuplet.num;
        }

        return (long)duration;
    }
}
