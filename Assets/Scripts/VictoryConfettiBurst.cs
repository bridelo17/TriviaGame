using UnityEngine;

public class VictoryConfettiBurst : MonoBehaviour
{
    public ParticleSystem confettiSystem;

    private void Awake()
    {
        if (confettiSystem != null)
        {
            confettiSystem.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }
    }

    public void TriggerVictoryConfetti()
    {
        if (confettiSystem == null) return;
        confettiSystem.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        confettiSystem.Play();
    }

    public void StopConfetti()
    {
        if (confettiSystem == null) return;
        confettiSystem.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
    }
}