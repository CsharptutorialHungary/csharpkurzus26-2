using System;
using System.Collections.Generic;
using System.Text;

using GPMIDIConvert.Core.Domain.Storage.Interfaces;
using GPMIDIConvert.Core.Domain.Tunings;
using GPMIDIConvert.Core.FileReader.GPIF_Extraction;
using GPMIDIConvert.Core.FileReader.Interfaces;
using GPMIDIConvert.Core.Serialization;

namespace GPMIDIConvert.Core.Domain.Storage;

/// <summary>
/// EventCollectionBuilder összehangol minden lépést eddig:
/// 1. a fájl kinyerését (IGPIFExtractor-al)
/// 2. XML-deszerializálását (GPIFDeserializer-el)
/// 3. időzítésszámítását (GPToMIDITimingCalculator-el)
/// 4. hangjegykinyerését összehangoló osztály (GPNoteScraper-el)
/// Mindez felépíti a teljes GuitarProScore tartományi modellt
/// </summary>
public class EventCollectionBuilder : IEventCollectionBuilder
{
    private readonly IGPIFExtractor _extractor;
    private readonly GPIFDeserializer _deserializer;
    private readonly ITimingCalculator _calculator;

    private readonly IGPNoteScraper _noteScraper;

    /// <summary>
    /// Konstruktor létrehozza az EventCollectionBuilder
    /// osztály új példányát a szükséges 4 függőségek befecskendezésével.
    /// </summary>
    public EventCollectionBuilder(IGPIFExtractor extractor, GPIFDeserializer deserializer, ITimingCalculator calculator, IGPNoteScraper noteScraper)
    {
        _extractor = extractor;
        _deserializer = deserializer;
        _calculator = calculator;
        _noteScraper = noteScraper;
    }

    /// <summary>
    /// BuildScoreFromFile 
    /// 
    /// 1. Beolvas egy Guitar Pro fájlt a megadott elérési útról
    /// 2. deszerializálja .gpif tartalmát
    /// 3. felépíti a GuitarProScore" példányt, úgy hogy továbbítja a felépített modellt
    /// és a TPQN értéket a belső build metódusnak.
    /// 
    /// </summary>
    public GuitarProScore BuildScoreFromFile(string path, int ticksperquarternote)
    {
        string xmlContent = Task.Run(() => _extractor.ExtractGpifXmlAsync(path)).GetAwaiter().GetResult();
        GPIF gpif = _deserializer.Deserialize(xmlContent);

        return Build(gpif, ticksperquarternote);
    }

    /// <summary>
    /// A deszerializált GPIF objektumból indexelt szótárakat készít,
    /// és sávonként felépíti a GuitarProScore objektumot.
    /// 
    /// 
    /// 1. guitarProTracks: Inicializálja a feldolgozott hangsávok eredmény-listáját.
    /// 
    /// 2. int[] trackTuningPitches: Kiolvassa az aktuális sáv hangolásának MIDI-hangmagasságait.
    /// 3. guitarStrings: Létrehozza a húrok listáját a hangolástömb méretével.
    /// 4. trackTuning: Összeállítja a sáv hangolását leíró GuitarTuning objektumot.
    /// 5. notesList = ExtractNotesForTrack-al kinyeri az aktuális sáv összes GuitarProNote hangjegyét az időzítésekkel és artikulációkkal együtt.
    /// 6. trackName: ebbe menti el a sáv nevét 'rawTrack.Name' használatával,
    /// ha ez null, akkor sztring interpolációval $"Track {rawTrack.id}" tartalék nevet ad neki.
    /// 7. guitarProTracks.Add(new GuitarProTrack(...));: Hozzáadja a felépített GuitarProTrack példányt a sávok listájához.
    /// 8. return new GuitarProScore(...);: Visszaadja a címet, előadót és a felépített sávlistát tartalmazó <see cref="GuitarProScore"/> objektumot.
    /// </summary>
    private GuitarProScore Build(GPIF gpif, int ticksperquarternote)
    {
        var bars = gpif.Bars.ToDictionary(bar => bar.id);
        var voices = gpif.Voices.ToDictionary(voice => voice.id);
        var beats = gpif.Beats.ToDictionary(beat => beat.id);
        var notes = gpif.Notes.ToDictionary(note => note.id);
        var rhythms = gpif.Rhythms.ToDictionary(rhythm => rhythm.id);

        var guitarProTracks = new List<GuitarProTrack>();

        if (gpif.Tracks?.Track != null)
        {
            for (int trackindex = 0; trackindex < gpif.Tracks.Track.Length; trackindex++)
            {
                var rawTrack = gpif.Tracks.Track[trackindex];

                int[] trackTuningPitches = _noteScraper.ExtractTrackTuning(rawTrack);

                var guitarStrings = new List<GuitarString>(trackTuningPitches.Length);
                for (int i = 0; i < trackTuningPitches.Length; i++)
                {

                    guitarStrings.Add(new GuitarString(
                        StringIndex: i + 1,
                        MidiPitch: trackTuningPitches[i],
                        maxFret: int.MaxValue
                        ));
                }
                var trackTuning = new GuitarTuning(guitarStrings);

                List<GuitarProNote> notesList = ExtractNotesForTrack(
                    gpif,
                    trackindex,
                    trackTuningPitches,
                    ticksperquarternote,
                    bars,
                    voices,
                    beats,
                    notes,
                    rhythms);

                string trackName;

                if (rawTrack.Name != null)
                {
                    trackName = rawTrack.Name;
                }
                else
                {
                    trackName = $"Track {rawTrack.id}";
                }

                guitarProTracks.Add(new GuitarProTrack(
                    TrackID: rawTrack.id,
                    Name: trackName,
                    Notes: notesList,
                    Tuning: trackTuning));
            }
        }

        return new GuitarProScore(
            Title: gpif.Score?.Title,
            Artist: gpif.Score?.Artist,
            Tracks: guitarProTracks);
    }

    /// <summary>
    /// Végighalad a MasterBars ütemeken egy adott sávra vonatkozóan, kiszámítja az ütések és hangjegyek tick-időzítéseit,
    /// és összegyűjti a sáv GuitarProNote hangjegyeit.
    /// 
    /// 1. resultnotes : a kinyert hangjegyek listáját.
    /// 2. absolutetick: globális időmutatót, amely az aktuális ütem kezdő tickjét követi.
    /// 3. Végigiterál a kotta összes globális ütemén gpif.MasterBars-ban
    /// 5. currentMeasureStartTick: Elmenti az éppen feldolgozott ütem kezdő tick-pozícióját.
    /// 6. Szétbontja a sávokhoz tartozó ütemazonosítók sztringjét.
    /// 7. Kiválasztja és egész számmá alakítja az aktuális sávhoz tartozó ütem-azonosítót.
    /// 8. Kikeresi a sáv adott ütemét a 'bars' szótárból.
    /// 9. voiceIDs: Szétbontja az ütemben szereplő szólam-azonosítókat.
    /// 10. Kikeresi a fő GPIFVoice szólamobjektumot a 'voices' szótárból.
    /// 11. beatIDs: Szétbontja a szólamban található ütés-azonosítókat.
    /// 12. currentBeatTick: Az aktuális ütés kezdő tickjét az ütem kezdő tickjére állítja.
    /// 13. Végiglépked a szólam ütésein foreach-el.
    /// 14. Kikeresi a GPIFBeat ütésobjektumot a beats szótárból.
    /// 15. rhythm: Az ütés, vagyis a Rhythm.@ref hivatkozása alapján kikeresi a GPIFRhythm ritmusobjektumot.
    /// 16. beatDurationTicks: CalculateRhythmTicks-el kiszámítja az ütés hosszát MIDI tickben.
    /// 17. noteIDs: Szétbontja az ütéshez tartozó hangjegy-azonosítókat.
    /// 18. Végiglépked az ütésben megszólaló hangjegyek azonosítóin.
    /// 19. note: kikeresi a GPIFNote hangjegyobjektumot a 'notes' szótárból.
    /// 20. scrapedNote: NoteScraper-el kinyeri a hangjegy adatait és artikulációit GuitarProNote rekorddá.
    /// 21. Hozzáadja a feldolgozott GuitarProNote példányt az eredmény-listához.
    /// 22. Előrelépteti az aktuális ütés tick-pozícióját az ütés hosszával.
    /// 23. Előrelépteti a globális tick-számlálót a teljes ütem hosszával a következő ütemhez.
    /// 24. Visszaadja a kinyert GuitarProNote hangjegyek listáját.
    /// </summary>
    private List<GuitarProNote> ExtractNotesForTrack(
        GPIF gpif,
        int trackindex,
        int[] trackTuningPitches,
        int ticksperquarternote,
        IReadOnlyDictionary<int, GPIFBar> bars,
        IReadOnlyDictionary<int, GPIFVoice> voices,
        IReadOnlyDictionary<int, GPIFBeat> beats,
        IReadOnlyDictionary<int, GPIFNote> notes,
        IReadOnlyDictionary<int, GPIFRhythm> rhythms)
    {
        var resultnotes = new List<GuitarProNote>();
        long absolutetick = 0;

        if (gpif.MasterBars == null)
        {
            return resultnotes;
        }

        foreach (var masterbar in gpif.MasterBars)
        {
            long currentMeasureStartTick = absolutetick;
            string[] barIDs = masterbar.Bars.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            int barID = int.Parse(barIDs[trackindex]);

            var bar = bars[barID];
            string[] voiceIDs = bar.Voices.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            if (voiceIDs.Length > 0 && voiceIDs[0] != "-1")
            {
                var voice = voices[int.Parse(voiceIDs[0])];
                string[] beatIDs = voice.Beats?.Split(' ', StringSplitOptions.RemoveEmptyEntries);

                long currentBeatTick = currentMeasureStartTick;

                if (beatIDs != null)
                {
                    foreach (var beatIDstring in beatIDs)
                    {
                        var beat = beats[int.Parse(beatIDstring)];
                        var rhythm = rhythms[beat.Rhythm.@ref];

                        long beatDurationTicks = _calculator.CalculateRhythmTicks(rhythm, ticksperquarternote);

                        if (!string.IsNullOrEmpty(beat.Notes))
                        {
                            string[] noteIDs = beat.Notes.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                            foreach (var noteIDstring in noteIDs)
                            {
                                var note = notes[int.Parse(noteIDstring)];

                                GuitarProNote scrapedNote = _noteScraper.NoteScraper(
                                    note: note,
                                    beat: beat,
                                    trackTuningPitches: trackTuningPitches,
                                    startTick: currentBeatTick,
                                    durationTicks: beatDurationTicks);

                                resultnotes.Add(scrapedNote);
                            }
                        }

                        currentBeatTick += beatDurationTicks;
                    }
                }
            }

            absolutetick += _calculator.CalculateMeasureTicks(masterbar.Time, ticksperquarternote);
        }

        return resultnotes;
    }
}
