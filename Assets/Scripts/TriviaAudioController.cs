using UnityEngine;

public class TriviaAudioController : MonoBehaviour
{
    [Header("Clips")]
    public AudioClip gameplayThemeClip;
    public AudioClip timesUpClip;
    public AudioClip correctClip;
    public AudioClip incorrectClip;
    public AudioClip victoryClip;

    [Header("Volumes")]
    [Range(0f, 1f)] public float gameplayThemeVolume = 0.45f;
    [Range(0f, 1f)] public float sfxVolume = 0.85f;

    private AudioSource musicSource;
    private AudioSource sfxSource;

    private void Awake()
    {
        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.playOnAwake = false;
        musicSource.loop = true;
        musicSource.volume = gameplayThemeVolume;

        sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.playOnAwake = false;
        sfxSource.loop = false;
        sfxSource.volume = sfxVolume;
    }

    public void StartGameplayTheme()
    {
        if (gameplayThemeClip == null) return;

        musicSource.volume = gameplayThemeVolume;
        if (musicSource.clip != gameplayThemeClip)
        {
            musicSource.clip = gameplayThemeClip;
        }

        if (!musicSource.isPlaying)
        {
            musicSource.Play();
        }
    }

    public void StopGameplayTheme()
    {
        if (musicSource.isPlaying)
        {
            musicSource.Stop();
        }
    }

    public void PlayTimesUpSound()
    {
        StopGameplayTheme();
        PlaySFX(timesUpClip);
    }

    public void PlayCorrectSound()
    {
        StopGameplayTheme();
        PlaySFX(correctClip);
    }

    public void PlayIncorrectSound()
    {
        StopGameplayTheme();
        PlaySFX(incorrectClip);
    }

    public void PlayVictorySound()
    {
        StopGameplayTheme();
        PlaySFX(victoryClip);
    }

    private void PlaySFX(AudioClip clip)
    {
        if (clip == null) return;
        sfxSource.PlayOneShot(clip, sfxVolume);
    }
}