using UnityEngine;
using UnityEngine.SceneManagement;

public class Audio_Manager : MonoBehaviour
{
    public static Audio_Manager instance;

    [Header("Audio Sources")]
    [SerializeField] private AudioSource backgroundMusic;
    [SerializeField] private AudioSource buttonClickSound;

    private bool isMusicMuted;
    private bool isSFXMuted;

    private void Awake()
    {
        // Prevent duplicate Audio Managers.
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;

        // Keep Audio Manager alive between scenes.
        DontDestroyOnLoad(gameObject);

        // Load previously saved mute settings.
        isMusicMuted = PlayerPrefs.GetInt("MusicMuted", 0) == 1;
        isSFXMuted = PlayerPrefs.GetInt("SFXMuted", 0) == 1;

        ApplyAudioSettings();

        // Start background music.
        if (backgroundMusic != null)
        {
            backgroundMusic.loop = true;

            if (backgroundMusic.clip != null && !backgroundMusic.isPlaying)
            {
                backgroundMusic.Play();
            }
        }
    }

    // Apply saved mute settings.
    private void ApplyAudioSettings()
    {
        if (backgroundMusic != null)
            backgroundMusic.mute = isMusicMuted;

        if (buttonClickSound != null)
            buttonClickSound.mute = isSFXMuted;
    }

    // Play button clicking sound.
    public void PlayButtonClick()
    {
        if (isSFXMuted || buttonClickSound == null)
            return;

        if (buttonClickSound.clip != null)
        {
            buttonClickSound.PlayOneShot(buttonClickSound.clip);
        }
    }

    // Toggle Background Music.
    public void ToggleMusic()
    {
        isMusicMuted = !isMusicMuted;

        PlayerPrefs.SetInt("MusicMuted", isMusicMuted ? 1 : 0);
        PlayerPrefs.Save();

        ApplyAudioSettings();
    }

    // Toggle Sound Effects.
    public void ToggleSFX()
    {
        isSFXMuted = !isSFXMuted;

        PlayerPrefs.SetInt("SFXMuted", isSFXMuted ? 1 : 0);
        PlayerPrefs.Save();

        ApplyAudioSettings();
    }

    // Get current mute states.
    public bool IsMusicMuted => isMusicMuted;
    public bool IsSFXMuted => isSFXMuted;
}
