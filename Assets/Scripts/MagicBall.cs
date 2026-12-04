using UnityEngine;

public class MagicBall : MonoBehaviour
{
    public ParticleSystem magicParticles;
    public AudioSource magicSound;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            magicParticles.Play();
            magicSound.Play();
        }
    }
}