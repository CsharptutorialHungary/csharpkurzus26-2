using System;
using System.Collections.Generic;
using System.Text;

namespace GPMIDIConvert.Core.Domain.Configs.Interfaces;

public interface ILibraryConfig<T> where T : new()
{
    T LoadConfig();
    void SaveConfig(T settings);
    T ResetConfig();
}
