using UnityEngine;
using Assets.Scripts._2.BUS.Features.Sound;

[RequireComponent(typeof(ParticleSystem))]
public class FireworkSound : MonoBehaviour
{
    [Header("Assign your launch (pew) sound controller here")]
    public SoundPlayController launchSoundController;

    [Header("Assign your explode sound controller here")]
    public SoundPlayController explodeSoundController;

    private ParticleSystem ps;
    private ParticleSystem.Particle[] buffer;
    private int previousAliveCount;

    void Awake()
    {
        ps = GetComponent<ParticleSystem>();
        buffer = new ParticleSystem.Particle[ps.main.maxParticles];
        previousAliveCount = 0;
    }

    void LateUpdate()
    {
        // grab all alive particles
        int alive = ps.GetParticles(buffer);

        // how many were just born?
        int births = alive - previousAliveCount;
        if (births > 0)
        {
            for (int i = 0; i < births; i++)
                launchSoundController.PlaySoundCustom();
        }

        // how many just died?
        int deaths = previousAliveCount - alive;
        if (deaths > 0)
        {
            for (int i = 0; i < deaths; i++)
                explodeSoundController.PlaySoundCustom();
        }

        // store for next frame
        previousAliveCount = alive;

        // restore particles array in case others need it
        ps.SetParticles(buffer, alive);
    }
}
