using UnityEngine;

public class PlaySoundOnTrigger : MonoBehaviour
{
    public AudioSource audioSource;
    private bool hasPlayed = false;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !hasPlayed)
        {
            if (audioSource != null) audioSource.Play();
            hasPlayed = true;
        }
    }

    // Obje kapanıp açıldığında sıfırlansın ki sonraki turlarda tekrar çalışsın
    private void OnDisable() => hasPlayed = false;
}