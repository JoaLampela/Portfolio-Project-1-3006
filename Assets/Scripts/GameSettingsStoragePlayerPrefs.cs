using UnityEngine;

public static class GameSettingsStoragePlayerPrefs
{
    public static GameSettings Current { get; } = Load();

    public static GameSettings Load()
    {
        return new GameSettings
        {
            masterVolume = Mathf.Clamp01(PlayerPrefs.GetFloat("MasterVolume", 0.5f)),
            soundEnabled = PlayerPrefs.GetInt("SoundEnabled", 1) == 1
        };
    }

    public static void Save()
    {
        PlayerPrefs.SetFloat("MasterVolume", Current.masterVolume);
        PlayerPrefs.SetInt("SoundEnabled", Current.soundEnabled ? 1 : 0);
        PlayerPrefs.Save();
    }
}
