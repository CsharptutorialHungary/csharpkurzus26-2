using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

using GPMIDIConvert.Core.Domain.Storage;

namespace GPMIDIConvert.Core.Domain.MIDI_Conversion.Templates;

public abstract class InstrumentProfile
{
    public abstract string LibraryName { get; }

    public MIDIScore TranslateScore(GuitarProScore score, int ticksPerQuarterNote)
    {
        var midiTracks = new List<MIDITrack>(score.Tracks.Count);

        foreach (var gpTrack in score.Tracks)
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
            ProcessNoteArticulation(track, note, newEventList);
        }

        var sorted = newEventList
            .OrderBy(e => e.absoluteTick)
            .ToList();

        return new MIDITrack(track.TrackID, track.Name, sorted);
    }

    public static void AddNote(List<MIDIEvent> eventList, GuitarProNote note)
    {
        int channel = note.StringNumber;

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

    public virtual void ProcessNoteArticulation(GuitarProTrack track, GuitarProNote note, List<MIDIEvent> eventList)
    {
        if (note.Articulations is null || note.Articulations.Count == 0)
        {
            AddNote(eventList, note);
            return;
        }

        GuitarProNote processedNote = note;

        foreach (var articulation in note.Articulations)
        {
            if (articulation is LetRingArticulation)
            {
                long newEndTick = LetRingExtend(track, note);
                processedNote = processedNote with
                {
                    DurationTicks = newEndTick - note.StartTick
                };
            }
        }

        AddNote(eventList, processedNote);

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
}