using UnityEngine;

[RequireComponent(typeof(ParticleSystem))]
public sealed class ParticleBurstPlayer : MonoBehaviour
{
    public void PlayBurst()
    {
        ParticleSystem particles = GetComponent<ParticleSystem>();
        particles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        particles.Play(true);
    }
}
