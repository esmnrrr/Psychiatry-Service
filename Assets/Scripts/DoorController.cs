using UnityEngine;

public class DoorController : MonoBehaviour
{
    [Header("Ayarlar")]
    public Animator doorAnimator; // Kapının animatörü
    public string openTriggerName = "Open"; // Animatördeki tetikleyici adı
    
    private bool isPlayerNear = false;
    private bool isOpened = false;

    void Update()
    {
        // Oyuncu yakındaysa, kapı kapalıysa ve E'ye basarsa
        if (isPlayerNear && !isOpened && Input.GetKeyDown(KeyCode.E))
        {
            OpenDoor();
        }
    }

    private void OpenDoor()
    {
        isOpened = true;
        doorAnimator.SetTrigger(openTriggerName); // Animasyonu başlat
        FindAnyObjectByType<PlayerController>().ToggleInteractionUI(false); // UI'ı kapat
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !isOpened)
        {
            isPlayerNear = true;
            other.GetComponent<PlayerController>().ToggleInteractionUI(true); // UI'ı aç
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerNear = false;
            other.GetComponent<PlayerController>().ToggleInteractionUI(false); // UI'ı kapat
        }
    }
}