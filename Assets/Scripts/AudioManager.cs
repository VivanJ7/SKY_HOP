
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Audio Clips")]
    [SerializeField] private AudioClip birdFlap;
    [SerializeField] private AudioClip scoreChime;
    [SerializeField] private AudioClip pipeImpact;
    [SerializeField] private AudioClip groundThump;
    [SerializeField] private AudioClip gameOverSound;
    [SerializeField] private AudioClip uiClick;

    [Header("New Audio Clips")]
    [SerializeField] private AudioClip gameStartSound;
    [SerializeField] private AudioClip newBestSound;

    [Header("Background Music")]
    [SerializeField] private AudioSource musicSource;

    [Range(0f, 1f)]
    [SerializeField] private float musicVolume = 0.22f;

    [Header("Audio Settings")]
    [Range(0f, 1f)]
    [SerializeField] private float masterVolume = 0.75f;

    private const string VolumeKey = "FlappyBird_MasterVolume";
    private const string MusicVolumeKey = "FlappyBird_MusicVolume";
    private const string MuteKey = "FlappyBird_IsMuted";

    private AudioSource audioSource;

    public float MasterVolume => masterVolume;
    public float MusicVolume => musicVolume;
    public bool IsMuted { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        audioSource = GetComponent<AudioSource>();

        audioSource.playOnAwake = false;
        audioSource.loop = false;

        masterVolume = PlayerPrefs.GetFloat(
            VolumeKey, masterVolume
        );

        musicVolume = PlayerPrefs.GetFloat(
            MusicVolumeKey, musicVolume
        );

        IsMuted = PlayerPrefs.GetInt(MuteKey, 0) == 1;

        audioSource.volume = masterVolume;
        audioSource.mute = IsMuted;

        if (musicSource != null)
        {
            musicSource.playOnAwake = false;
            musicSource.loop = true;
            musicSource.volume = musicVolume;
            musicSource.mute = IsMuted;
            musicSource.spatialBlend = 0f;
        }
    }

    private void Start()
    {
        PlayBackgroundMusic();
    }

    public void PlayBackgroundMusic()
    {
        if (musicSource == null || IsMuted || musicVolume <= 0f)
            return;

        if (!musicSource.isPlaying)
            musicSource.Play();
    }

    public void StopBackgroundMusic()
    {
        if (musicSource != null)
            musicSource.Stop();
    }

    public void PlayFlap() => PlaySound(birdFlap);
    public void PlayScore() => PlaySound(scoreChime);
    public void PlayPipeImpact() => PlaySound(pipeImpact);
    public void PlayGroundThump() => PlaySound(groundThump);
    public void PlayGameOver() => PlaySound(gameOverSound);
    public void PlayUIClick() => PlaySound(uiClick);

    public void PlayStart()
    {
        PlaySound(gameStartSound);
    }

    public void PlayNewBest()
    {
        PlaySound(newBestSound);
    }

    private void PlaySound(AudioClip clip)
    {
        if (clip == null || audioSource == null || IsMuted)
            return;

        audioSource.PlayOneShot(clip, masterVolume);
    }

    public void SetMasterVolume(float volume)
    {
        masterVolume = Mathf.Clamp01(volume);

        if (audioSource != null)
            audioSource.volume = masterVolume;

        PlayerPrefs.SetFloat(VolumeKey, masterVolume);
        PlayerPrefs.Save();
    }

    public void SetMusicVolume(float volume)
    {
        musicVolume = Mathf.Clamp01(volume);

        if (musicSource != null)
        {
            musicSource.volume = musicVolume;

            if (musicVolume > 0f && !IsMuted &&
                !musicSource.isPlaying)
            {
                musicSource.Play();
            }
        }

        PlayerPrefs.SetFloat(MusicVolumeKey, musicVolume);
        PlayerPrefs.Save();
    }

    public void ToggleMute()
    {
        IsMuted = !IsMuted;

        if (audioSource != null)
            audioSource.mute = IsMuted;

        if (musicSource != null)
            musicSource.mute = IsMuted;

        PlayerPrefs.SetInt(MuteKey, IsMuted ? 1 : 0);
        PlayerPrefs.Save();

        Debug.Log(IsMuted ? "SOUND MUTED" : "SOUND UNMUTED");
    }
}
