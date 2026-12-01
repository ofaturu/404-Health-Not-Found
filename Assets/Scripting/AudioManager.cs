using UnityEngine;

public class AudioManager : MonoBehaviour
{
    private static AudioManager _instance;

    public static AudioManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindObjectOfType<AudioManager>();
                if (_instance == null)
                {
                    GameObject go = new GameObject("AudioManager");
                    _instance = go.AddComponent<AudioManager>();
                }
            }
            return _instance;
        }
    }

    [Header("Audio Sources")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource sfxSource;

    [Header("Music Tracks")]
    [SerializeField] private AudioClip menuMusic;

    [Header("UI SFX")]
    [SerializeField] private AudioClip uiHoverSound;
    [SerializeField] private AudioClip uiClickSound;
    [SerializeField] private AudioClip uiConfirmSound;
    [SerializeField] private AudioClip uiBackSound;

    [Header("Gameplay SFX")]
    [SerializeField] private AudioClip jumpSound;
    [SerializeField] private AudioClip laptopThrowSound;
    [SerializeField] private AudioClip pickupSound;
    [SerializeField] private AudioClip damageSound;
    [SerializeField] private AudioClip deathSound;

    public float MusicVolume { get; private set; } = 0.7f;
    public float SFXVolume { get; private set; } = 0.7f;

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }

        _instance = this;
        DontDestroyOnLoad(gameObject);

        EnsureAudioSources();
        LoadResourcesFallback();
        LoadVolumeSettings();
    }

    private void Start()
    {
        if (musicSource != null && !musicSource.isPlaying && menuMusic != null)
        {
            PlayMusic(menuMusic);
        }
    }

    private void EnsureAudioSources()
    {
        if (musicSource == null)
        {
            musicSource = gameObject.AddComponent<AudioSource>();
            musicSource.loop = true;
            musicSource.playOnAwake = false;
        }

        if (sfxSource == null)
        {
            sfxSource = gameObject.AddComponent<AudioSource>();
            sfxSource.loop = false;
            sfxSource.playOnAwake = false;
        }
    }

    public void LoadResourcesFallback()
    {
        if (menuMusic == null) menuMusic = Resources.Load<AudioClip>("Audio/Music/bgm_menu_ambient_forest");

        if (uiHoverSound == null) uiHoverSound = Resources.Load<AudioClip>("Audio/SFX/UI/sfx_ui_hover");
        if (uiClickSound == null) uiClickSound = Resources.Load<AudioClip>("Audio/SFX/UI/sfx_ui_click");
        if (uiConfirmSound == null) uiConfirmSound = Resources.Load<AudioClip>("Audio/SFX/UI/sfx_ui_confirm");
        if (uiBackSound == null) uiBackSound = Resources.Load<AudioClip>("Audio/SFX/UI/sfx_ui_back");

        if (jumpSound == null) jumpSound = Resources.Load<AudioClip>("Audio/SFX/Gameplay/sfx_jump");
        if (laptopThrowSound == null) laptopThrowSound = Resources.Load<AudioClip>("Audio/SFX/Gameplay/sfx_laptop_throw");
        if (pickupSound == null) pickupSound = Resources.Load<AudioClip>("Audio/SFX/Gameplay/sfx_pickup");
        if (damageSound == null) damageSound = Resources.Load<AudioClip>("Audio/SFX/Gameplay/sfx_damage");
        if (deathSound == null) deathSound = Resources.Load<AudioClip>("Audio/SFX/Gameplay/sfx_death");
    }

    // ==========================================
    // VOLUME CONTROL
    // ==========================================

    public void LoadVolumeSettings()
    {
        MusicVolume = PlayerPrefs.GetFloat("MusicVolume", 0.7f);
        SFXVolume = PlayerPrefs.GetFloat("SFXVolume", 0.7f);

        ApplyVolumes();
    }

    public void SetMusicVolume(float volume)
    {
        MusicVolume = Mathf.Clamp01(volume);
        if (musicSource != null)
        {
            musicSource.volume = MusicVolume;
        }
        PlayerPrefs.SetFloat("MusicVolume", MusicVolume);
        PlayerPrefs.Save();
    }

    public void SetSFXVolume(float volume)
    {
        SFXVolume = Mathf.Clamp01(volume);
        if (sfxSource != null)
        {
            sfxSource.volume = SFXVolume;
        }
        PlayerPrefs.SetFloat("SFXVolume", SFXVolume);
        PlayerPrefs.Save();
    }

    private void ApplyVolumes()
    {
        if (musicSource != null) musicSource.volume = MusicVolume;
        if (sfxSource != null) sfxSource.volume = SFXVolume;
    }

    // ==========================================
    // MUSIC PLAYBACK
    // ==========================================

    public void PlayMusic(AudioClip clip = null)
    {
        EnsureAudioSources();
        if (clip == null) clip = menuMusic;
        if (clip == null) return;

        if (musicSource.clip == clip && musicSource.isPlaying) return;

        musicSource.clip = clip;
        musicSource.volume = MusicVolume;
        musicSource.Play();
    }

    public void StopMusic()
    {
        if (musicSource != null)
        {
            musicSource.Stop();
        }
    }

    // ==========================================
    // SFX PLAYBACK
    // ==========================================

    public void PlaySFX(AudioClip clip, float volumeScale = 1f)
    {
        if (clip == null) return;
        EnsureAudioSources();
        sfxSource.PlayOneShot(clip, SFXVolume * Mathf.Clamp01(volumeScale));
    }

    // UI Sounds
    public void PlayHover() => PlaySFX(uiHoverSound, 0.6f);
    public void PlayClick() => PlaySFX(uiClickSound);
    public void PlayConfirm() => PlaySFX(uiConfirmSound);
    public void PlayBack() => PlaySFX(uiBackSound);

    // Gameplay Sounds
    public void PlayJump() => PlaySFX(jumpSound);
    public void PlayLaptopThrow() => PlaySFX(laptopThrowSound);
    public void PlayPickup() => PlaySFX(pickupSound);
    public void PlayDamage() => PlaySFX(damageSound);
    public void PlayDeath() => PlaySFX(deathSound);

    // ==========================================
    // SETTERS FOR INSPECTOR / CODE ASSIGNMENT
    // ==========================================

    public void AssignClips(
        AudioClip music,
        AudioClip hover, AudioClip click, AudioClip confirm, AudioClip back,
        AudioClip jump, AudioClip laptop, AudioClip pickup, AudioClip damage, AudioClip death)
    {
        if (music != null) menuMusic = music;
        if (hover != null) uiHoverSound = hover;
        if (click != null) uiClickSound = click;
        if (confirm != null) uiConfirmSound = confirm;
        if (back != null) uiBackSound = back;
        if (jump != null) jumpSound = jump;
        if (laptop != null) laptopThrowSound = laptop;
        if (pickup != null) pickupSound = pickup;
        if (damage != null) damageSound = damage;
        if (death != null) deathSound = death;
    }
}
