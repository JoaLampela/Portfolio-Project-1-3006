using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class MainMenuUIController : MonoBehaviour
{
    [SerializeField] private ScenePathSO _gameplayScene;
    [SerializeField] private AudioVolumeController _audio;
    [SerializeField] private PanelRenderer _renderer;
    private VisualElement _mainMenu, _settingsMenu;
    private Button _play, _settings, _quit, _back;
    private Slider _volume;
    private Toggle _sound;
    private Label _volumeValue;

    private void OnEnable()
    {
        _renderer.RegisterUIReloadCallback(OnUIReload);
    }

    private void Start()
    {
        ApplyAudio();
    }

    private void OnUIReload(PanelRenderer renderer, VisualElement root)
    {
        Unsubscribe();

        _mainMenu = root.Q<VisualElement>("MainMenuPanel");
        _settingsMenu = root.Q<VisualElement>("SettingsPanel");
        _play = root.Q<Button>("PlayButton");
        _settings = root.Q<Button>("SettingsButton");
        _quit = root.Q<Button>("QuitButton");
        _back = root.Q<Button>("BackButton");
        _volume = root.Q<Slider>("VolumeSlider");
        _sound = root.Q<Toggle>("SoundToggle");
        _volumeValue = root.Q<Label>("VolumeValue");

        _play.clicked += Play;
        _settings.clicked += ShowSettings;
        _quit.clicked += Quit;
        _back.clicked += Back;
        _volume.RegisterValueChangedCallback(OnVolumeChanged);
        _sound.RegisterValueChangedCallback(OnSoundEnabledChanged);

        RefreshControls();
        _mainMenu.style.display = DisplayStyle.Flex;
        _settingsMenu.style.display = DisplayStyle.None;
    }

    private void ShowSettings()
    {
        RefreshControls();
        _mainMenu.style.display = DisplayStyle.None;
        _settingsMenu.style.display = DisplayStyle.Flex;
    }

    private void Back()
    {
        GameSettingsStorage.Save();
        _settingsMenu.style.display = DisplayStyle.None;
        _mainMenu.style.display = DisplayStyle.Flex;
    }

    private void OnVolumeChanged(ChangeEvent<float> evt)
    {
        GameSettingsStorage.CurrentSettings.masterVolume = evt.newValue;
        UpdateVolumeLabel();
        ApplyAudio();
    }

    private void OnSoundEnabledChanged(ChangeEvent<bool> evt)
    {
        GameSettingsStorage.CurrentSettings.soundEnabled = evt.newValue;
        _volume.SetEnabled(evt.newValue);
        ApplyAudio();
    }

    private void RefreshControls()
    {
        GameSettings settings = GameSettingsStorage.CurrentSettings;
        _volume.SetValueWithoutNotify(settings.masterVolume);
        _sound.SetValueWithoutNotify(settings.soundEnabled);
        _volume.SetEnabled(settings.soundEnabled);
        UpdateVolumeLabel();
    }

    private void UpdateVolumeLabel()
    {
        float volume = GameSettingsStorage.CurrentSettings.masterVolume;
        float db = 20f * Mathf.Log10(Mathf.Max(volume, 0.0001f));
        _volumeValue.text = $"{db:0.0} dB";
    }

    private void ApplyAudio()
    {
        GameSettings settings = GameSettingsStorage.CurrentSettings;
        _audio.Apply(settings.masterVolume, settings.soundEnabled);
    }

    private void Play() => SceneManager.LoadScene(_gameplayScene.Path);
    private void Quit() => Application.Quit();

    private void Unsubscribe()
    {
        if (_play != null) _play.clicked -= Play;
        if (_settings != null) _settings.clicked -= ShowSettings;
        if (_quit != null) _quit.clicked -= Quit;
        if (_back != null) _back.clicked -= Back;
        if (_volume != null) _volume.UnregisterValueChangedCallback(OnVolumeChanged);
        if (_sound != null) _sound.UnregisterValueChangedCallback(OnSoundEnabledChanged);
    }

    private void OnDisable()
    {
        _renderer.UnregisterUIReloadCallback(OnUIReload);
        Unsubscribe();
    }
}
