using UnityEngine;

public class InteractableDoor : MonoBehaviour
{
    [SerializeField] private GameObject crosshairPrompt; // "E'ye bas" ikonu
    [SerializeField] private Animator doorAnimator;

    public bool IsOpen { get; private set; } = false;
    private bool playerInRange = false;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        playerInRange = true;
        if (!IsOpen) crosshairPrompt.SetActive(true);
    }

    // private void OnTriggerExit(Collider other)
    // {
    //     if (!other.CompareTag("Player")) return;
    //     playerInRange = false;
    //     crosshairPrompt.SetActive(false);

    //     // Oyuncu uzaklaştığında kapıyı kapat
    //     if (IsOpen)
    //     {
    //         IsOpen = false;
    //         doorAnimator.SetBool("IsOpen", false);
    //     }
    // }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        
        playerInRange = false;
        crosshairPrompt.SetActive(false);

        // KONTROL: Oyuncu geniş kutudan ne zaman çıkıyor?
        Debug.Log("GENİŞ KUTU: Oyuncu alandan ÇIKTI! Kapı kapanıyor.");

        if (IsOpen)
        {
            IsOpen = false;
            doorAnimator.SetBool("IsOpen", false);
        }
    }

    private void Update()
    {
        if (playerInRange && !IsOpen && Input.GetKeyDown(KeyCode.E))
        {
            OpenDoor();
        }
    }

    private void OpenDoor()
    {
        IsOpen = true;
        // SetTrigger yerine bizim eski şalter sistemimizi (Bool) kullanıyoruz
        doorAnimator.SetBool("IsOpen", true); 
        crosshairPrompt.SetActive(false);
    }
}