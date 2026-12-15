using UnityEngine;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{
    private static AudioManager _instance;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Bootstrap()
    {
        _ = Instance;
    }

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
    [SerializeField] private AudioSource ambienceSource;
    [SerializeField] private AudioSource sfxSource;

    [Header("Music Tracks")]
    [SerializeField] private AudioClip menuMusic;
    [SerializeField] private AudioClip level1Music;
    [SerializeField] private AudioClip level2Music;
    [SerializeField] private AudioClip level3Music;
    [SerializeField] private AudioClip quizMusic;
    [SerializeField] private AudioClip hiddenEndingMusic;
    [SerializeField] private AudioClip gameOverMusic;

    [Header("Ambience Loops")]
    [SerializeField] private AudioClip forestAmbience;
    [SerializeField] private AudioClip lavaAmbience;
    [SerializeField] private AudioClip winterAmbience;
    [SerializeField] private AudioClip roomAmbience;

    [Header("UI SFX")]
    [SerializeField] private AudioClip uiHoverSound;
    [SerializeField] private AudioClip uiClickSound;
    [SerializeField] private AudioClip uiConfirmSound;
    [SerializeField] private AudioClip uiBackSound;
    [SerializeField] private AudioClip uiDialogueBlipSound;
    [SerializeField] private AudioClip uiPanelOpenSound;

    [Header("Gameplay SFX")]
    [SerializeField] private AudioClip jumpSound;
    [SerializeField] private AudioClip landSound;
    [SerializeField] private AudioClip footstepSound;
    [SerializeField] private AudioClip laptopThrowSound;
    [SerializeField] private AudioClip enemyHitSound;
    [SerializeField] private AudioClip enemyDefeatSound;
    [SerializeField] private AudioClip pickupSound;
    [SerializeField] private AudioClip keyCollectSound;
    [SerializeField] private AudioClip waterCheckpointSound;
    [SerializeField] private AudioClip coffeeHealSound;
    [SerializeField] private AudioClip respawnSound;
    [SerializeField] private AudioClip portalEnterSound;
    [SerializeField] private AudioClip portalLockedSound;
    [SerializeField] private AudioClip damageSound;
    [SerializeField] private AudioClip deathSound;

    [Header("Quiz & Event SFX")]
    [SerializeField] private AudioClip quizStartSound;
    [SerializeField] private AudioClip quizCorrectSound;
    [SerializeField] private AudioClip quizWrongSound;
    [SerializeField] private AudioClip levelCompleteSound;
    [SerializeField] private AudioClip endingWakeSound;

    [Header("Mix Settings")]
    [SerializeField] private float ambienceMixScale = 0.35f;

    public float MusicVolume { get; private set; } = 0.7f;
    public float SFXVolume { get; private set; } = 0.7f;

    private AudioClip lastLevelMusic;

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

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void Start()
    {
        PlaySceneMusicAndAmbience(SceneManager.GetActiveScene().name);
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        PlaySceneMusicAndAmbience(scene.name);
    }

    private void EnsureAudioSources()
    {
        if (musicSource == null)
        {
            musicSource = gameObject.AddComponent<AudioSource>();
            musicSource.loop = true;
            musicSource.playOnAwake = false;
        }

        if (ambienceSource == null)
        {
            ambienceSource = gameObject.AddComponent<AudioSource>();
            ambienceSource.loop = true;
            ambienceSource.playOnAwake = false;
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
        // Music
        if (menuMusic == null) menuMusic = Resources.Load<AudioClip>("Audio/Music/bgm_menu_ambient_forest");
        if (level1Music == null) level1Music = Resources.Load<AudioClip>("Audio/Music/bgm_level1_forest");
        if (level2Music == null) level2Music = Resources.Load<AudioClip>("Audio/Music/bgm_level2_dungeon");
        if (level3Music == null) level3Music = Resources.Load<AudioClip>("Audio/Music/bgm_level3_winter");
        if (quizMusic == null) quizMusic = Resources.Load<AudioClip>("Audio/Music/bgm_quiz_encounter");
        if (hiddenEndingMusic == null) hiddenEndingMusic = Resources.Load<AudioClip>("Audio/Music/bgm_hidden_ending");
        if (gameOverMusic == null) gameOverMusic = Resources.Load<AudioClip>("Audio/Music/bgm_gameover");

        // Ambience
        if (forestAmbience == null) forestAmbience = Resources.Load<AudioClip>("Audio/Ambience/amb_forest_breeze");
        if (lavaAmbience == null) lavaAmbience = Resources.Load<AudioClip>("Audio/Ambience/amb_lava_rumble");
        if (winterAmbience == null) winterAmbience = Resources.Load<AudioClip>("Audio/Ambience/amb_winter_wind");
        if (roomAmbience == null) roomAmbience = Resources.Load<AudioClip>("Audio/Ambience/amb_room_hum");

        // UI SFX
        if (uiHoverSound == null) uiHoverSound = Resources.Load<AudioClip>("Audio/SFX/UI/sfx_ui_hover");
        if (uiClickSound == null) uiClickSound = Resources.Load<AudioClip>("Audio/SFX/UI/sfx_ui_click");
        if (uiConfirmSound == null) uiConfirmSound = Resources.Load<AudioClip>("Audio/SFX/UI/sfx_ui_confirm");
        if (uiBackSound == null) uiBackSound = Resources.Load<AudioClip>("Audio/SFX/UI/sfx_ui_back");
        if (uiDialogueBlipSound == null) uiDialogueBlipSound = Resources.Load<AudioClip>("Audio/SFX/UI/sfx_ui_dialogue_blip");
        if (uiPanelOpenSound == null) uiPanelOpenSound = Resources.Load<AudioClip>("Audio/SFX/UI/sfx_ui_panel_open");

        // Gameplay SFX
        if (jumpSound == null) jumpSound = Resources.Load<AudioClip>("Audio/SFX/Gameplay/sfx_jump");
        if (landSound == null) landSound = Resources.Load<AudioClip>("Audio/SFX/Gameplay/sfx_land");
        if (footstepSound == null) footstepSound = Resources.Load<AudioClip>("Audio/SFX/Gameplay/sfx_footstep");
        if (laptopThrowSound == null) laptopThrowSound = Resources.Load<AudioClip>("Audio/SFX/Gameplay/sfx_laptop_throw");
        if (enemyHitSound == null) enemyHitSound = Resources.Load<AudioClip>("Audio/SFX/Gameplay/sfx_enemy_hit");
        if (enemyDefeatSound == null) enemyDefeatSound = Resources.Load<AudioClip>("Audio/SFX/Gameplay/sfx_enemy_defeat");
        if (pickupSound == null) pickupSound = Resources.Load<AudioClip>("Audio/SFX/Gameplay/sfx_pickup");
        if (keyCollectSound == null) keyCollectSound = Resources.Load<AudioClip>("Audio/SFX/Gameplay/sfx_key_collect");
        if (waterCheckpointSound == null) waterCheckpointSound = Resources.Load<AudioClip>("Audio/SFX/Gameplay/sfx_water_checkpoint");
        if (coffeeHealSound == null) coffeeHealSound = Resources.Load<AudioClip>("Audio/SFX/Gameplay/sfx_coffee_heal");
        if (respawnSound == null) respawnSound = Resources.Load<AudioClip>("Audio/SFX/Gameplay/sfx_respawn");
        if (portalEnterSound == null) portalEnterSound = Resources.Load<AudioClip>("Audio/SFX/Gameplay/sfx_portal_enter");
        if (portalLockedSound == null) portalLockedSound = Resources.Load<AudioClip>("Audio/SFX/Gameplay/sfx_portal_locked");
        if (damageSound == null) damageSound = Resources.Load<AudioClip>("Audio/SFX/Gameplay/sfx_damage");
        if (deathSound == null) deathSound = Resources.Load<AudioClip>("Audio/SFX/Gameplay/sfx_death");

        // Quiz & Event SFX
        if (quizStartSound == null) quizStartSound = Resources.Load<AudioClip>("Audio/SFX/Events/sfx_quiz_start");
        if (quizCorrectSound == null) quizCorrectSound = Resources.Load<AudioClip>("Audio/SFX/Events/sfx_quiz_correct");
        if (quizWrongSound == null) quizWrongSound = Resources.Load<AudioClip>("Audio/SFX/Events/sfx_quiz_wrong");
        if (levelCompleteSound == null) levelCompleteSound = Resources.Load<AudioClip>("Audio/SFX/Events/sfx_level_complete");
        if (endingWakeSound == null) endingWakeSound = Resources.Load<AudioClip>("Audio/SFX/Events/sfx_ending_wake");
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
        ApplyVolumes();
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
        if (ambienceSource != null) ambienceSource.volume = MusicVolume * ambienceMixScale;
        if (sfxSource != null) sfxSource.volume = SFXVolume;
    }

    // ==========================================
    // SCENE MUSIC & AMBIENCE
    // ==========================================

    public void PlaySceneMusicAndAmbience(string sceneName)
    {
        string key = (sceneName ?? string.Empty).ToLowerInvariant();
        AudioClip targetMusic = menuMusic;
        AudioClip targetAmbience = forestAmbience;

        if (key.Contains("level1") || key.Contains("game1"))
        {
            targetMusic = level1Music != null ? level1Music : menuMusic;
            targetAmbience = forestAmbience;
        }
        else if (key.Contains("level2"))
        {
            targetMusic = level2Music != null ? level2Music : menuMusic;
            targetAmbience = lavaAmbience;
        }
        else if (key.Contains("level3"))
        {
            targetMusic = level3Music != null ? level3Music : menuMusic;
            targetAmbience = winterAmbience;
        }
        else if (key.Contains("hidden"))
        {
            targetMusic = hiddenEndingMusic != null ? hiddenEndingMusic : menuMusic;
            targetAmbience = roomAmbience;
        }

        lastLevelMusic = targetMusic;
        PlayMusic(targetMusic);
        PlayAmbience(targetAmbience);
    }

    public void PlayMusic(AudioClip clip = null)
    {
        EnsureAudioSources();
        if (clip == null) clip = menuMusic;
        if (clip == null) return;

        if (musicSource.clip == clip && musicSource.isPlaying && musicSource.loop) return;

        musicSource.loop = true;
        musicSource.clip = clip;
        musicSource.volume = MusicVolume;
        musicSource.Play();
    }

    public void PlayQuizMusic()
    {
        if (quizMusic == null) return;
        EnsureAudioSources();
        if (musicSource.clip != quizMusic && musicSource.clip != gameOverMusic)
        {
            lastLevelMusic = musicSource.clip;
        }
        PlayMusic(quizMusic);
    }

    public void RestoreLevelMusic()
    {
        if (lastLevelMusic != null)
        {
            PlayMusic(lastLevelMusic);
        }
        else
        {
            PlaySceneMusicAndAmbience(SceneManager.GetActiveScene().name);
        }
    }

    public void PlayGameOverMusic()
    {
        if (gameOverMusic == null) return;
        EnsureAudioSources();
        musicSource.loop = false;
        musicSource.clip = gameOverMusic;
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

    public void PlayAmbience(AudioClip clip)
    {
        EnsureAudioSources();
        if (clip == null)
        {
            StopAmbience();
            return;
        }

        if (ambienceSource.clip == clip && ambienceSource.isPlaying) return;

        ambienceSource.loop = true;
        ambienceSource.clip = clip;
        ambienceSource.volume = MusicVolume * ambienceMixScale;
        ambienceSource.Play();
    }

    public void StopAmbience()
    {
        if (ambienceSource != null)
        {
            ambienceSource.Stop();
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
    public void PlayDialogueBlip() => PlaySFX(uiDialogueBlipSound, 0.35f);
    public void PlayPanelOpen() => PlaySFX(uiPanelOpenSound, 0.75f);

    // Gameplay Sounds
    public void PlayJump() => PlaySFX(jumpSound);
    public void PlayLand() => PlaySFX(landSound, 0.65f);
    public void PlayFootstep() => PlaySFX(footstepSound, 0.4f);
    public void PlayLaptopThrow() => PlaySFX(laptopThrowSound);
    public void PlayEnemyHit() => PlaySFX(enemyHitSound);
    public void PlayEnemyDefeat() => PlaySFX(enemyDefeatSound);
    public void PlayPickup() => PlaySFX(pickupSound);
    public void PlayKeyCollect() => PlaySFX(keyCollectSound != null ? keyCollectSound : pickupSound);
    public void PlayWaterCheckpoint() => PlaySFX(waterCheckpointSound != null ? waterCheckpointSound : pickupSound);
    public void PlayCoffeeHeal() => PlaySFX(coffeeHealSound != null ? coffeeHealSound : pickupSound);
    public void PlayRespawn() => PlaySFX(respawnSound);
    public void PlayPortalEnter() => PlaySFX(portalEnterSound);
    public void PlayPortalLocked() => PlaySFX(portalLockedSound);
    public void PlayDamage() => PlaySFX(damageSound);
    public void PlayDeath() => PlaySFX(deathSound);

    // Quiz & Event Sounds
    public void PlayQuizStart() => PlaySFX(quizStartSound);
    public void PlayQuizCorrect() => PlaySFX(quizCorrectSound);
    public void PlayQuizWrong() => PlaySFX(quizWrongSound);
    public void PlayLevelComplete() => PlaySFX(levelCompleteSound);
    public void PlayEndingWake() => PlaySFX(endingWakeSound);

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
