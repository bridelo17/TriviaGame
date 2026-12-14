using System.Collections;
using UnityEngine;

public class TriviaAudioController : MonoBehaviour
{
    [Header("Setup Panel Music")]
    public AudioSource setupMusicSource;
    public AudioClip setupMusicClip;
    [Range(0f, 1f)] public float setupMusicVolume = 0.45f;
    public float setupFadeOutDuration = 0.8f;

    [Header("Gameplay Music & SFX")]
    public AudioSource gameplayMusicSource;
    public AudioClip gameplayMusicClip;
    [Range(0f, 1f)] public float gameplayMusicVolume = 0.35f;
    public float gameplayFadeOutDuration = 0.6f;

    public AudioSource sfxSource;
    public AudioClip correctClip;
    public AudioClip incorrectClip;
    public AudioClip timesUpClip;
    public AudioClip victoryClip;

    private Coroutine setupMusicFadeRoutine;
    private Coroutine gameplayMusicFadeRoutine;

    public void PlaySetupMusic()
    {
        if (setupMusicSource == null || setupMusicClip == null) return;

        if (setupMusicFadeRoutine != null)
        {
            StopCoroutine(setupMusicFadeRoutine);
            setupMusicFadeRoutine = null;
        }

        setupMusicSource.Stop();
        setupMusicSource.clip = setupMusicClip;
        setupMusicSource.loop = true;
        setupMusicSource.volume = setupMusicVolume;
        setupMusicSource.Play();
    }

    public void FadeOutSetupMusic(float duration = -1f)
    {
        if (setupMusicSource == null) return;

        float fadeTime = duration > 0f ? duration : setupFadeOutDuration;

        if (setupMusicFadeRoutine != null)
        {
            StopCoroutine(setupMusicFadeRoutine);
            setupMusicFadeRoutine = null;
        }

        if (!setupMusicSource.isPlaying || fadeTime <= 0.01f)
        {
            setupMusicSource.Stop();
            setupMusicSource.volume = setupMusicVolume;
            return;
        }

        setupMusicFadeRoutine = StartCoroutine(FadeOutSetupMusicRoutine(fadeTime));
    }

    private IEnumerator FadeOutSetupMusicRoutine(float duration)
    {
        float startVolume = setupMusicSource.volume;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            setupMusicSource.volume = Mathf.Lerp(startVolume, 0f, t);
            yield return null;
        }

        setupMusicSource.volume = 0f;
        setupMusicSource.Stop();
        setupMusicSource.volume = setupMusicVolume;
        setupMusicFadeRoutine = null;
    }

    public void StartGameplayTheme()
    {
        if (gameplayMusicSource == null || gameplayMusicClip == null) return;

        if (gameplayMusicFadeRoutine != null)
        {
            StopCoroutine(gameplayMusicFadeRoutine);
            gameplayMusicFadeRoutine = null;
        }

        if (gameplayMusicSource.isPlaying && gameplayMusicSource.clip == gameplayMusicClip)
        {
            gameplayMusicSource.volume = gameplayMusicVolume;
            return;
        }

        gameplayMusicSource.clip = gameplayMusicClip;
        gameplayMusicSource.loop = true;
        gameplayMusicSource.volume = gameplayMusicVolume;
        gameplayMusicSource.Play();
    }

    public void FadeOutGameplayTheme(float duration = -1f)
    {
        if (gameplayMusicSource == null) return;

        float fadeTime = duration > 0f ? duration : gameplayFadeOutDuration;

        if (gameplayMusicFadeRoutine != null)
        {
            StopCoroutine(gameplayMusicFadeRoutine);
            gameplayMusicFadeRoutine = null;
        }

        if (!gameplayMusicSource.isPlaying || fadeTime <= 0.01f)
        {
            gameplayMusicSource.Stop();
            gameplayMusicSource.volume = gameplayMusicVolume;
            return;
        }

        gameplayMusicFadeRoutine = StartCoroutine(FadeOutGameplayThemeRoutine(fadeTime));
    }

    private IEnumerator FadeOutGameplayThemeRoutine(float duration)
    {
        float startVolume = gameplayMusicSource.volume;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            gameplayMusicSource.volume = Mathf.Lerp(startVolume, 0f, t);
            yield return null;
        }

        gameplayMusicSource.volume = 0f;
        gameplayMusicSource.Stop();
        gameplayMusicSource.volume = gameplayMusicVolume;
        gameplayMusicFadeRoutine = null;
    }

    public void StopGameplayTheme()
    {
        if (gameplayMusicFadeRoutine != null)
        {
            StopCoroutine(gameplayMusicFadeRoutine);
            gameplayMusicFadeRoutine = null;
        }

        if (gameplayMusicSource != null)
        {
            gameplayMusicSource.Stop();
            gameplayMusicSource.volume = gameplayMusicVolume;
        }
    }

    public void PlayCorrectSound()
    {
        PlaySfx(correctClip);
    }

    public void PlayIncorrectSound()
    {
        PlaySfx(incorrectClip);
    }

    public void PlayTimesUpSound()
    {
        PlaySfx(timesUpClip);
    }

    public void PlayVictorySound()
    {
        StopGameplayTheme();
        PlaySfx(victoryClip);
    }

    private void PlaySfx(AudioClip clip)
    {
        if (sfxSource != null && clip != null)
        {
            sfxSource.PlayOneShot(clip);
        }
    }
}