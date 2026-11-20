using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.Text.Json;

using GPMIDIConvert.Core.Domain.Configs.Interfaces;

namespace GPMIDIConvert.Core.Domain.Configs;

public class JsonLibraryConfig<T> : ILibraryConfig<T> where T : new()
{
    private readonly string _filePath;
    private static readonly JsonSerializerOptions options = new()
    {
        WriteIndented = true
    };

    public JsonLibraryConfig(string path)
    {
        _filePath = path;
    }
    public T LoadConfig()
    {
        if (!File.Exists(_filePath))
        {
            var defaults = new T();
            SaveConfig(defaults);
            return defaults;
        }

        string jsonTxt = File.ReadAllText(_filePath);
        return JsonSerializer.Deserialize<T>(jsonTxt, options) ?? new T();
    }

    public T ResetConfig()
    {
        var defaults = new T();
        SaveConfig(defaults);
        return defaults;
    }

    public void SaveConfig(T settings)
    {
        string? directory = Path.GetDirectoryName(_filePath);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        string json = JsonSerializer.Serialize(settings, options);
        File.WriteAllText(_filePath, json);
    }
}
