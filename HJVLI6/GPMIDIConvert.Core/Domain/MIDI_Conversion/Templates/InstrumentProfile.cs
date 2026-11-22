using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

using GPMIDIConvert.Core.Domain.Storage;
using GPMIDIConvert.Core.Domain.Tunings;

using Spectre.Console;

namespace GPMIDIConvert.Core.Domain.MIDI_Conversion.Templates;

public abstract class InstrumentProfile
{
    public abstract string LibraryName { get; }
    public abstract GuitarTuning Tuning { get; }

    public int TicksPerQuarterNote { get; set; } = 480;

    public MIDIScore TranslateScore(GuitarProScore score, int ticksPerQuarterNote)
    {
        List<GuitarProTrack> tracksCompatible = ValidateScoreTuning(score);

        var midiTracks = new List<MIDITrack>(tracksCompatible.Count);

        foreach (var gpTrack in tracksCompatible)
        {
            midiTracks.Add(CreateTracks(gpTrack));
        }

        return new MIDIScore(ticksPerQuarterNote, midiTracks);
    }

    public MIDITrack CreateTracks(GuitarProTrack track)
    {
        var newEventList = new List<MIDIEvent>();

        newEventList.Add(new TrackNameMetaEvent(0, track.Name));

        foreach (var note in track.Notes)
        {
            int remappedChannel = RemapNoteToMIDIChannel(track, note);

            ProcessNoteArticulation(track, note, remappedChannel, newEventList);
        }

        var sorted = newEventList
            .OrderBy(e => e.absoluteTick)
            .ToList();

        return new MIDITrack(track.TrackID, track.Name, sorted);
    }

    public static void AddNote(List<MIDIEvent> eventList, GuitarProNote note, int channel)
    {

        eventList.Add(new NoteOnMIDIEvent(
            AbsoluteTick: note.StartTick,
            Channel: channel,
            Pitch: note.MidiPitch,
            Velocity: note.Velocity
        ));

        eventList.Add(new NoteOffMIDIEvent(
            AbsoluteTick: note.StartTick + note.DurationTicks,
            Channel: channel,
            Pitch: note.MidiPitch,
            Velocity: 0
        ));
    }

    public virtual void ProcessNoteArticulation(GuitarProTrack track, GuitarProNote note, int channel, List<MIDIEvent> eventList)
    {
        if (IsTieDestination(note))
        {
            return;
        }

        if (note.Articulations is null || note.Articulations.Count == 0)
        {
            AddNote(eventList, note, channel);
            return;
        }

        GuitarProNote processedNote = note;

        foreach (var articulation in note.Articulations)
        {
            switch (articulation)
            {
                case TieArticulation { isOrigin: true }:
                    long extendedDuration = CalculateTiedNoteDuration(track, note);
                    processedNote = processedNote with
                    {
                        DurationTicks = extendedDuration
                    };
                    break;

                case LetRingArticulation:
                    long newEndTick = LetRingExtend(track, note);
                    processedNote = processedNote with
                    {
                        DurationTicks = newEndTick - note.StartTick
                    };
                    break;
            }
        }

        AddNote(eventList, processedNote, channel);

    }

    public static long LetRingExtend(GuitarProTrack track, GuitarProNote note)
    {
        long newEndTick = note.StartTick + note.DurationTicks;

        if (note.Articulations is null || !note.Articulations.Any(a => a is LetRingArticulation))
        {
            return newEndTick;
        }

        var notesWithGreaterStartTick = track.Notes.Where(n => n.StartTick > note.StartTick).OrderBy(n => n.StartTick);

        foreach (var next in notesWithGreaterStartTick)
        {
            if (next.StringNumber == note.StringNumber)
            {
                newEndTick = Math.Max(note.StartTick + 1, next.StartTick - 1);
                break;
            }

            if (next.Articulations is null || !next.Articulations.Any(a => a is LetRingArticulation))
            {
                newEndTick = Math.Max(note.StartTick + 1, next.StartTick - 1);
                break;
            }
            long nextEndTick = next.StartTick + next.DurationTicks;
            if (nextEndTick > newEndTick)
            {
                newEndTick = nextEndTick;
            }
        }

        return newEndTick;
    }

    public int RemapNoteToMIDIChannel(GuitarProTrack track, GuitarProNote note)
    {
        List<GuitarString> trackStrings = track.Tuning.Strings.OrderByDescending(str => str.MidiPitch).ToList();

        List<GuitarString> libraryStrings = Tuning.Strings.OrderByDescending(str => str.MidiPitch).ToList();

        int sortedIndex = trackStrings.FindIndex(str => str.StringIndex == note.StringNumber);

        if (sortedIndex < 0)
        {
            throw new InvalidOperationException($"String index {note.StringNumber} does not exist in track '{track.Name}'.");
        }

        if (sortedIndex >= libraryStrings.Count)
        {
            sortedIndex = libraryStrings.Count - 1;
        }

        GuitarString targetString = libraryStrings[sortedIndex];
        return targetString.StringIndex - 1;
    }

    public virtual int IsTrackTuningCompatible(GuitarProTrack track)
    {
        List<GuitarString> trackStrings = track.Tuning.Strings.OrderByDescending(str => str.MidiPitch).ToList();

        List<GuitarString> libraryStrings = Tuning.Strings.OrderByDescending(str => str.MidiPitch).ToList();

        if (trackStrings.Count > libraryStrings.Count)
        {
            return 4;
        }


        var trackToLibraryString = new Dictionary<int, GuitarString>(trackStrings.Count);

        bool hasLowerTrackPitch = false;

        for (int i = 0; i < trackStrings.Count; i++)
        {
            GuitarString trackString = trackStrings[i];
            GuitarString libraryString = libraryStrings[i];

            if (trackString.MidiPitch > libraryString.MidiPitch)
            {
                return 4;
            }

            if (trackString.MidiPitch < libraryString.MidiPitch)
            {
                hasLowerTrackPitch = true;
            }

            trackToLibraryString[trackString.StringIndex] = libraryString;
        }


        if (track.Notes is not null)
        {
            foreach (var note in track.Notes)
            {
                if (!trackToLibraryString.TryGetValue(note.StringNumber, out GuitarString? libraryString))
                {
                    return 4;
                }

                if (note.MidiPitch > libraryString.MidiPitch + libraryString.maxFret)
                {
                    return 4;
                }
            }
        }

        if (hasLowerTrackPitch)
        {

            GuitarString lowestLibraryString = libraryStrings[libraryStrings.Count - 1];

            if (track.Notes is not null)
            {
                foreach (var note in track.Notes)
                {
                    if (note.MidiPitch < lowestLibraryString.MidiPitch)
                    {
                        return 3;
                    }
                }
            }

            return 2;
        }

        if (libraryStrings.Count > trackStrings.Count)
        {
            return 1;
        }

        return 0;
    }

    public List<GuitarProTrack> ValidateScoreTuning(GuitarProScore score)
    {
        var lowerTuningTracks = new List<GuitarProTrack>();
        var unsupportedRangeTracks = new List<GuitarProTrack>();
        var incompatibleTracks = new List<GuitarProTrack>();

        foreach (var track in score.Tracks)
        {
            int compatibilityCode = IsTrackTuningCompatible(track);

            switch (compatibilityCode)
            {
                case 2:
                    lowerTuningTracks.Add(track);
                    break;
                case 3:
                    unsupportedRangeTracks.Add(track);
                    break;
                case 4:
                    incompatibleTracks.Add(track);
                    break;
            }
        }

        if (lowerTuningTracks.Count == 0 && unsupportedRangeTracks.Count == 0 && incompatibleTracks.Count == 0)
        {
            return score.Tracks;
        }

        RenderWarningPanels(lowerTuningTracks, unsupportedRangeTracks, incompatibleTracks);

        var flaggedTrackIds = lowerTuningTracks.Concat(unsupportedRangeTracks).Concat(incompatibleTracks).Select(t => t.TrackID).ToList();

        string choice = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .Title($"[yellow]Some tracks do not match {Markup.Escape(LibraryName)}'s native tuning. How would you like to proceed?[/]")
                .AddChoices(
                    "Skip flagged tracks",
                    "Translate all tracks anyway"
                ));

        if (choice == "Skip flagged tracks")
        {
            return score.Tracks.Where(trk => !flaggedTrackIds.Contains(trk.TrackID)).ToList();
        }

        return score.Tracks;
    }

    private static void RenderWarningPanels(List<GuitarProTrack> lowerTuningTracks, List<GuitarProTrack> unsupportedRangeTracks, List<GuitarProTrack> incompatibleTracks)
    {
        if (lowerTuningTracks.Count > 0)
        {
            string lowerBody = string.Join("\n", lowerTuningTracks.Select(t => $"• [bold]{Markup.Escape(t.Name)}[/] (ID: {t.TrackID})"));

            var lowerPanel = new Panel(new Markup(lowerBody))
                .Header($"[yellow]Lower Tuning (Playable Higher on Neck) ({lowerTuningTracks.Count})[/]")
                .Border(BoxBorder.Rounded)
                .BorderColor(Color.Yellow)
                .Expand();

            AnsiConsole.Write(lowerPanel);
        }

        if (unsupportedRangeTracks.Count > 0)
        {
            string unsupportedBody = string.Join("\n", unsupportedRangeTracks.Select(t => $"• [bold]{Markup.Escape(t.Name)}[/] (ID: {t.TrackID})"));

            var unsupportedPanel = new Panel(new Markup(unsupportedBody))
                .Header($"[orange1]Lower Tuning (Out of Range Below Lowest String) ({unsupportedRangeTracks.Count})[/]")
                .Border(BoxBorder.Rounded)
                .BorderColor(Color.Orange1)
                .Expand();

            AnsiConsole.Write(unsupportedPanel);
        }

        if (incompatibleTracks.Count > 0)
        {
            string incompatibleBody = string.Join("\n", incompatibleTracks.Select(t => $"• [bold]{Markup.Escape(t.Name)}[/] (ID: {t.TrackID})"));

            var incompatiblePanel = new Panel(new Markup(incompatibleBody))
                .Header($"[red]Incompatible Tuning / Exceeds Max Fret ({incompatibleTracks.Count})[/]")
                .Border(BoxBorder.Rounded)
                .BorderColor(Color.Red)
                .Expand();

            AnsiConsole.Write(incompatiblePanel);
        }
    }

    public virtual bool HasArticulation(GuitarProNote note, NoteArticulation articulation)
    {
        if (note.Articulations is null)
        {
            return false;
        }

        if (note.Articulations.Any(a => a.GetType() == articulation.GetType()))
        {
            return true;
        }

        return false;
    }

    public bool ShouldSkipKeyswitch(GuitarProTrack track, GuitarProNote note, NoteArticulation targetArticulation)
    {
        GuitarProNote? lowestStringNoteAtTick = track.Notes.Where(n => n.StartTick == note.StartTick && HasArticulation(n, targetArticulation)).OrderBy(n => n.StringNumber).FirstOrDefault();

        if (lowestStringNoteAtTick is not null && !lowestStringNoteAtTick.Equals(note))
        {
            return true;
        }


        GuitarProNote? previousNote = track.Notes.Where(n => n.StartTick < note.StartTick).OrderByDescending(n => n.StartTick).FirstOrDefault();

        if (previousNote is not null)
        {
            bool previousBeatHadArticulation = track.Notes.Any(n => n.StartTick == previousNote.StartTick && HasArticulation(n, targetArticulation));

            if (previousBeatHadArticulation)
            {
                return true;
            }
        }

        return false;
    }

    public static bool neighbouringNotesAreSustain(GuitarProTrack track, GuitarProNote note)
    {
        GuitarProNote? previousNote = track.Notes.Where(n => n.StartTick < note.StartTick).OrderByDescending(n => n.StartTick).FirstOrDefault();

        if (previousNote is null)
        {
            return false;
        }

        bool previousChordIsSustain = track.Notes.Where(n => n.StartTick == previousNote.StartTick).All(IsSustain);

        return previousChordIsSustain;
    }

    public static bool IsSustain(GuitarProNote note)
    {
        if (note.Articulations is null || note.Articulations.Count == 0)
        {
            return true;
        }

        if (note.Articulations.All(a => a is TieArticulation))
        {
            return true;
        }

        if (note.Articulations.All(a => a is PickStrokeArticulation))
        {
            return true;
        }

        if (note.Articulations.All(a => a is HopoArticulation))
        {
            return true;
        }


        return false;
    }

    public static bool IsTieDestination(GuitarProNote note)
    {
        if (note.Articulations is null)
        {
            return false;
        }

        if (note.Articulations.Any(a => a is TieArticulation {
            isDestination: true }))
        {
            return true;
        }

        return false;
    }

    public static bool IsTieOrigin(GuitarProNote note)
    {
        if (note.Articulations is null)
        {
            return false;
        }

        if (note.Articulations.Any(a => a is TieArticulation {
            isOrigin: true }))
        {
            return true;
        }

        return false;
    }

    public static long CalculateTiedNoteDuration(GuitarProTrack track, GuitarProNote note)
    {
        long totalDuration = note.DurationTicks;


        List<GuitarProNote> subsequentNotesOnString = track.Notes.Where(n => n.StringNumber == note.StringNumber && n.StartTick > note.StartTick).OrderBy(n => n.StartTick).ToList();

        foreach (var next in subsequentNotesOnString)
        {
            if (IsTieDestination(next))
            {
                totalDuration += next.DurationTicks;

                if (!IsTieOrigin(next))
                {
                    break;
                }
            }
            else
            {
                break;
            }
        }

        return totalDuration;
    }
}