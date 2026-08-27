using UnityEngine;
using UnityEngine.Events;

public class TriggerEvent : MonoBehaviour
{
    [Header("Oyuncu Kutunun İçine Girince Ne Olsun?")]
    public UnityEvent onPlayerEnter;

    private void OnTriggerEnter(Collider other)
    {
        // Sadece çarpan obje "Player" etiketine sahipse çalışsın
        if (other.CompareTag("Player"))
        {
            onPlayerEnter.Invoke();
        }
    }
}