using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class MainMenuAudio : MonoBehaviour
{
    public AudioClip menuThemeClip;
    [Range(0f, 1f)] public float volume = 0.6f;

    private AudioSource audioSource;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.loop = true;
        audioSource.volume = volume;
    }

    private void Start()
    {
        if (menuThemeClip != null)
        {
            audioSource.clip = menuThemeClip;
            audioSource.volume = volume;
            audioSource.Play();
        }
    }

    private void OnDestroy()
    {
        if (audioSource != null && audioSource.isPlaying)
        {
            audioSource.Stop();
        }
    }
}