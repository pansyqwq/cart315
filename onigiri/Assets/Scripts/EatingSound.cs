using UnityEngine;

public class OpeningAnimationSound : MonoBehaviour
{
    public AudioSource audioSource;

    // NEW: Accept a different audio clip for each event.
    public void PlaySound(AudioClip sound)
    {
        if (audioSource != null && sound != null)
        {
            audioSource.PlayOneShot(sound);
        }
    }
}