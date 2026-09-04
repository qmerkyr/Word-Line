using Playgama;
using UnityEngine;

public class PlatformStateController : MonoBehaviour
{
    public static PlatformStateController Instance;

    public bool IsPaused { get; private set; }
    public bool IsAudioEnabled { get; private set; } = true;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        IsAudioEnabled = Bridge.platform.isAudioEnabled;
        ApplyAudioState(IsAudioEnabled);

        Bridge.platform.audioStateChanged += OnAudioStateChanged;
        Bridge.platform.pauseStateChanged += OnPauseStateChanged;
    }

    private void OnDestroy()
    {
        Bridge.platform.audioStateChanged -= OnAudioStateChanged;
        Bridge.platform.pauseStateChanged -= OnPauseStateChanged;
    }

    private void OnAudioStateChanged(bool isEnabled)
    {
        IsAudioEnabled = isEnabled;
        ApplyAudioState(isEnabled);
    }

    private void OnPauseStateChanged(bool isPaused)
    {
        IsPaused = isPaused;
        ApplyPauseState(isPaused);
    }

    private void ApplyAudioState(bool isEnabled)
    {
        AudioListener.volume = isEnabled ? 1f : 0f;
    }

    private void ApplyPauseState(bool isPaused)
    {
        Time.timeScale = isPaused ? 0f : 1f;
    }
}