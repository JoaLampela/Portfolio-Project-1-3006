using System;
using System.IO;
using UnityEngine;

public static class GameSettingsStorage
{
    private static readonly string _path = Path.Combine(Application.persistentDataPath, "settings.json");
    public static GameSettings CurrentSettings { get; } = Load();
    public static void Save()
    {
        string json = JsonUtility.ToJson(CurrentSettings, true);
        using FileStream stream = new(_path, FileMode.Create, FileAccess.Write);
        using StreamWriter writer = new(stream);
        writer.Write(json);
        Debug.Log($"Saved settings to path: {_path}");
    }

    public static GameSettings Load()
    {
        if (!File.Exists(_path)) return new GameSettings();

        using FileStream stream = new(_path, FileMode.Open, FileAccess.Read);
        using StreamReader reader = new(stream);
        return JsonUtility.FromJson<GameSettings>(reader.ReadToEnd()) ?? new GameSettings();
    }
}

[Serializable]
public class GameSettings
{
    public float masterVolume = 0.5f;
    public bool soundEnabled = true;
}
