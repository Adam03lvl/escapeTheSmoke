using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public AudioClip success;
    public AudioClip failure;
    public AudioSource audioSource;

    public void PlaySuccess()
    {
        audioSource.PlayOneShot(success);
    }

    public void PlayFailure()
    {
        audioSource.PlayOneShot(failure);
    }
}
