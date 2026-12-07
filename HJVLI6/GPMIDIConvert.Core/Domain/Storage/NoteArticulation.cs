using System;
using System.Collections.Generic;
using System.Text;

namespace GPMIDIConvert.Core.Domain.Storage;

/// <summary>
/// Absztrakt alap immutable rekord típus a Guitar Pro hangjegyeihez és ütéseihez kapcsolódó artikulációk és játékmódok reprezentálásához.
/// </summary>
public abstract record NoteArticulation;

/// <summary>
/// Tenyérrel tompítás (palm mute).
/// </summary>
public sealed record PalmMuteArticulation : NoteArticulation;
/// <summary>
/// Halott vagy tompított hangot jelöl (dead note).
/// </summary>
public sealed record DeadNoteArticulation : NoteArticulation;
/// <summary>
/// Ütésre vonatkozó csapott halott hangot jelöl (dead slap).
/// </summary>
public sealed record DeadSlapArticulation : NoteArticulation;
/// <summary>
/// Összecsengő, le nem tompított hangot jelöl (let ring).
/// </summary>
public sealed record LetRingArticulation : NoteArticulation;
/// <summary>
/// Kétkezes tapping technikát jelöl.
/// </summary>
public sealed record TapArticulation : NoteArticulation;
/// <summary>
/// Basszusgitáros slap technikát jelöl.
/// </summary>
public sealed record SlapArticulation : NoteArticulation;
/// <summary>
/// Basszusgitáros pop technikát jelöl.
/// </summary>
public sealed record PopArticulation : NoteArticulation;
/// <summary>
/// Szellemhangot jelöl (ghost note).
/// </summary>
public sealed record GhostNoteArticulation : NoteArticulation;

/// <summary>
/// Pengetési irányt leíró artikuláció.
/// 1. direction: A pengetés iránya ("Up" vagy "Down").
/// </summary>
public sealed record PickStrokeArticulation(string direction) : NoteArticulation;

/// <summary>
/// Akkordseprést (brush) leíró artikuláció.
/// 1. direction: A seprés iránya (pl. "Up" vagy "Down").
/// 2. durationTicks: A seprés időtartama MIDI tickben.
/// </summary>
public sealed record BrushArticulation(string direction, int durationTicks) : NoteArticulation;

/// <summary>
/// Arpeggio akkordfelbontást leíró artikuláció.
/// 1. direction: A felbontás iránya (pl. "Up" vagy "Down").
/// 2. durationTicks: Az arpeggio időtartama MIDI tickben.
/// </summary>
public sealed record ArpeggioArticulation(string direction, int durationTicks) : NoteArticulation;

public sealed record GolpeArticulation(string type) : NoteArticulation;

public sealed record OrnamentArticulation(string type) : NoteArticulation;


public sealed record GraceNoteArticulation(string placement) : NoteArticulation;

/// <summary>
/// Tremoló pengetést leíró artikuláció.
/// 1. fraction: A tremoló ritmikai osztása (pl. "1/4", "1/8").
/// </summary>
public sealed record TremoloPickingArticulation(string fraction) : NoteArticulation;
/// <summary>
/// Trillát leíró artikuláció.
/// 1. targetPitch: A trilla célhangjának MIDI-hangmagassága.
/// 2. speedTicks: A trilla váltási sebessége MIDI tickben.
/// </summary>
public sealed record TrillArticulation(int targetPitch, int speedTicks) : NoteArticulation;

/// <summary>
/// Hangsúlyt leíró artikuláció.
/// 1. accentFlags: A hangsúly típusát kódoló bitmaszk.
/// 
/// 1 = staccato, 
/// 4 = heavy accent / marcato, 
/// 8 = normal accent
/// több érték esetén a végérték a bitek összege.
/// </summary>
public sealed record AccentArticulation(int accentFlags) : NoteArticulation;
/// <summary>
/// Csúszást (slide) leíró artikuláció.
/// 1. slideFlags: A csúszás irányát és módját kódoló bitmaszk.
/// 
/// 1 = shift slide,
/// 2 = legato slide, 
/// 4 = slide out down, 
/// 8 = slide out up, 
/// 16 = slide in from below, 
/// 32 = slide in from above
/// több érték esetén a végérték a bitek összege).
/// 
/// </summary>
public sealed record SlideArticulation(int slideFlags) : NoteArticulation;

/// <summary>
/// Vibratót leíró artikuláció (normál vagy tremolókarral végzett).
/// 1. strength: A vibrato erőssége:
/// - "Slight", 
/// - "Wide"
/// 2. isTremolo: Igaz, ha tremolókarral létrehozott vibratóról van szó, egyébként hamis.
/// </summary>
public sealed record VibratoArticulation(string strength, bool isTremolo) : NoteArticulation;

/// <summary>
/// Hangátkötést (tie) leíró artikuláció.
/// 1. isOrigin: Igaz, ha a hang az átkötés kiindulópontja.
/// 2. isDestination: Igaz, ha a hang az átkötés végpontja.
/// </summary>
public sealed record TieArticulation(bool isOrigin, bool isDestination) : NoteArticulation;

/// <summary>
/// Kötött játékot (legato) leíró artikuláció.
/// 1. isOrigin: Igaz, ha az ütés a legato kiindulópontja.
/// 2. isDestination: Igaz, ha az ütés a legato végpontja.
/// </summary>
public sealed record LegatoArticulation(bool isOrigin, bool isDestination) : NoteArticulation;

/// <summary>
/// Hammer-on vagy pull-off (HOPO) átmenetet leíró artikuláció.
/// 1. isOrigin: Igaz, ha a hang a HOPO szekvencia kiindulópontja.
/// 2. isDestination: Igaz, ha a hang a HOPO szekvencia végpontja.
/// </summary>
public sealed record HopoArticulation(bool isOrigin, bool isDestination) : NoteArticulation;


/// <summary>
/// Üveghangot (harmonic) leíró artikuláció.
/// 1. Type: Az üveghang típusa:
/// - "Natural"
/// - "Artificial"
/// - "Pinch"
/// 2. Fret: Az üveghanghoz tartozó bundpozíció.
/// </summary>
public sealed record HarmonicArticulation(
    string Type,
    decimal Fret
) : NoteArticulation;


/// <summary>
/// Tremolókarral végzett hangmagasság-hajlítást (whammy bar) leíró artikuláció.
/// 1. OriginValue: A hajlítás kezdő értéke.
/// 2. OriginOffset: A kezdőpont időbeli eltolása.
/// 3. MiddleValue: A köztes hajlítási érték.
/// 4. MiddleOffset1: Az első köztes pont időbeli eltolása.
/// 5. MiddleOffset2: A második köztes pont időbeli eltolása.
/// 6. DestinationValue: A hajlítás végértéke.
/// 7. DestinationOffset: A végpont időbeli eltolása.
/// </summary>
public sealed record WhammyArticulation(
    decimal OriginValue,
    decimal OriginOffset,
    decimal MiddleValue,
    decimal MiddleOffset1,
    decimal MiddleOffset2,
    decimal DestinationValue,
    decimal DestinationOffset
) : NoteArticulation;


/// <summary>
/// Húrnyújtást (bend) leíró artikuláció.
/// 1. OriginValue: A nyújtás kezdő értéke.
/// 2. OriginOffset: A kezdőpont időbeli eltolása.
/// 3. MiddleValue: A köztes nyújtási érték.
/// 4. MiddleOffset1: Az első köztes pont időbeli eltolása.
/// 5. MiddleOffset2: A második köztes pont időbeli eltolása.
/// 6. DestinationValue: A nyújtás végértéke.
/// 7. DestinationOffset: A végpont időbeli eltolása.
/// </summary>
public sealed record BendArticulation(
    decimal OriginValue,
    decimal OriginOffset,
    decimal MiddleValue,
    decimal MiddleOffset1,
    decimal MiddleOffset2,
    decimal DestinationValue,
    decimal DestinationOffset
) : NoteArticulation;