using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Audio Sources")]
    [SerializeField]
    private AudioSource musicSource;

    [SerializeField]
    private AudioSource sfxSource;

    public AudioSource SFXSource => sfxSource;

    [SerializeField]
    private AudioSource treeSFX;

    [SerializeField]
    private AudioSource ambienceSource;

    [Header("Background Music")]
    [SerializeField]
    private AudioClip menuMusic;

    [SerializeField]
    private AudioClip gameplayMusic;

    [Header("Environment")]
    [SerializeField]
    private AudioClip farmAmbience;

    [Header("Sound Effects")]
    [SerializeField]
    private AudioClip coinCollectSound;

    [SerializeField]
    private AudioClip plantSeedSound;

    [SerializeField]
    private AudioClip cropWateringSound;

    [SerializeField]
    private AudioClip cropHarvestSound;

    [SerializeField]
    private AudioClip treeShakeSound;

    [SerializeField]
    private AudioClip fruitDropSound;

    [SerializeField]
    private AudioClip buttonClickSound;

    [Header("Volume Settings")]
    [Range(0f, 1f)]
    [SerializeField]
    private float musicVolume = 0.20f;

    [Range(0f, 1f)]
    [SerializeField]
    private float sfxVolume = 0.70f;

    [Range(0f, 1f)]
    [SerializeField]
    private float ambienceVolume = 0.25f;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

#if !UNITY_EDITOR
        Application.targetFrameRate = 60;
#endif

        musicSource.loop = true;
        musicSource.playOnAwake = false;

        ambienceSource.loop = true;
        ambienceSource.playOnAwake = false;

        sfxSource.playOnAwake = false;

        ApplyVolumes();
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    private void Start()
    {
        PlayMenuMusic();
        PlayFarmAmbience();
    }


    public void PlayMenuMusic()
    {
        PlayMusic(menuMusic);
    }

    public void PlayGameplayMusic()
    {
        PlayMusic(gameplayMusic);
    }

    public void PlayMusic(AudioClip clip)
    {
        if (clip == null || musicSource == null || musicSource.clip == clip)
            return;

        musicSource.Stop();
        musicSource.clip = clip;
        musicSource.Play();
    }

    public void StopMusic()
    {
        if (musicSource != null && musicSource.isPlaying)
            musicSource.Stop();
    }

    public void StopSFX()
    {
        if (sfxSource != null && sfxSource.isPlaying)
            sfxSource.Stop();
    }


    public void PlayFarmAmbience()
    {
        if (farmAmbience == null || ambienceSource == null)
            return;

        ambienceSource.clip = farmAmbience;
        ambienceSource.Play();
    }


    public void PlaySFX(AudioClip clip)
    {
        if (clip == null || sfxSource == null || sfxSource.isPlaying)
            return;

        sfxSource.PlayOneShot(clip, sfxVolume);
    }


    public void PlayCoinCollectSound()
    {
        PlaySFX(coinCollectSound);
    }

    public void PlayPlantSeedSound()
    {
        PlaySFX(plantSeedSound);
    }

    public void PlayCropWaterSound()
    {
        PlaySFX(cropWateringSound);
    }

    public void PlayCropHarvestSound()
    {
        PlaySFX(cropHarvestSound);
    }

    public void PlayTreeShakeSound()
    {
        if (treeSFX == null || treeShakeSound == null)
            return;

        if (treeSFX.isPlaying && treeSFX.clip == treeShakeSound)
            return;

        treeSFX.Stop();
        treeSFX.clip = treeShakeSound;
        treeSFX.loop = true;
        treeSFX.Play();
    }

    public void StopTreeShakeSound()
    {
        if (treeSFX != null && treeSFX.clip == treeShakeSound)
        {
            treeSFX.Stop();
            treeSFX.loop = false;
            treeSFX.clip = null;
        }
    }

    public void PlayFruitDropSound()
    {
        PlaySFX(fruitDropSound);
    }

    public void PlayButtonClickSound()
    {
        PlaySFX(buttonClickSound);
    }


    public void SetMusicVolume(float value)
    {
        musicVolume = Mathf.Clamp01(value);
        ApplyVolumes();
    }

    public void SetSFXVolume(float value)
    {
        sfxVolume = Mathf.Clamp01(value);
    }

    public void SetAmbienceVolume(float value)
    {
        ambienceVolume = Mathf.Clamp01(value);
        ApplyVolumes();
    }

    private void ApplyVolumes()
    {
        if (musicSource != null)
            musicSource.volume = musicVolume;

        if (ambienceSource != null)
            ambienceSource.volume = ambienceVolume;
    }
}
