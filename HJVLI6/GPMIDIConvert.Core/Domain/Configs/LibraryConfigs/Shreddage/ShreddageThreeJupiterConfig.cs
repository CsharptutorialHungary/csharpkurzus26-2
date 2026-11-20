using System;
using System.Collections.Generic;
using System.Text;

namespace GPMIDIConvert.Core.Domain.Configs.LibraryConfigs.Shreddage;

public sealed record ShreddageThreeJupiterConfig
{
    private readonly float _noteTimingRandomization = 0.0f;
    private readonly float _alternatePickingThreshold = 0.25f;

    public float NoteTimingRandomization
    {
        get => _noteTimingRandomization;
        init => _noteTimingRandomization = Math.Clamp(value, 0.0f, 1.0f);
    }
    public float AlternatePickingThreshold
    {
        get => _alternatePickingThreshold;
        init => _alternatePickingThreshold = Math.Max(0.0f, value);
    }
    public bool EconomyPicking { get; init; } = true;
}
