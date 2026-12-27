using UnityEngine;
using UnityEngine.Events;

public class PlayerAnimationEvent : MonoBehaviour
{
    [Header("Referance")]
    [SerializeField]
    private ParticleSystem seedPartical;

    [SerializeField]
    private ParticleSystem waterPartical;

    [SerializeField]
    private FootstepAudio footstepAudio;

    [Header("Events")]
    [SerializeField]
    private UnityEvent startHarvestingEvent;

    [SerializeField]
    private UnityEvent stopHarvestingEvent;

    public void PlaySeedPartical()
    {
        seedPartical.Play();
        AudioManager.Instance.PlayPlantSeedSound();
    }

    public void PlayWaterPartical()
    {
        if (!waterPartical.isPlaying)
        {
            waterPartical.Play();
            AudioManager.Instance.PlayCropWaterSound();
        }
    }

    public void StopWaterPartical()
    {
        if (waterPartical != null && waterPartical.isPlaying)
        {
            waterPartical.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            AudioManager.Instance.StopSFX();
        }
    }

    public void StopSeedPartical()
    {
        if (seedPartical != null && seedPartical.isPlaying)
            seedPartical.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
    }

    public void StartHarvestingCallBack()
    {
        startHarvestingEvent?.Invoke();
        if (!AudioManager.Instance.SFXSource.isPlaying)
            AudioManager.Instance.PlayCropHarvestSound();
    }

    public void StopHarvestingCallBack()
    {
        stopHarvestingEvent?.Invoke();
    }

    public void PlayFootSound()
    {
        footstepAudio.PlayFootstep();
    }
}
