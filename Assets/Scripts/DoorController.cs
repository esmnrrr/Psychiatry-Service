using UnityEngine;

public class DoorController : MonoBehaviour
{
    [Header("Ayarlar")]
    public Animator doorAnimator; 
    public string boolName = "IsOpen"; // Artık kapıyı bu şalterle yöneteceğiz
    
    private bool isPlayerNear = false;
    private bool isOpened = false; // Kapının güncel durumu

    void Update()
    {
        // Oyuncu yakındaysa, kapı KAPALIYSA ve E'ye basarsa
        if (isPlayerNear && !isOpened && Input.GetKeyDown(KeyCode.E))
        {
            OpenDoor();
        }
    }

    private void OpenDoor()
    {
        isOpened = true;
        
        // Animator'deki IsOpen şalterini kaldır (Kapıyı aç ve açık tut)
        doorAnimator.SetBool(boolName, true); 
        
        // Ekrondaki "E - Etkileşime Geç" yazısını kapat
        FindAnyObjectByType<PlayerController>().ToggleInteractionUI(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        // Oyuncu alana girerse ve kapı kapalıysa UI göster
        if (other.CompareTag("Player") && !isOpened)
        {
            isPlayerNear = true;
            other.GetComponent<PlayerController>().ToggleInteractionUI(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerNear = false;
            other.GetComponent<PlayerController>().ToggleInteractionUI(false);
            
            // OYUNCU UZAKLAŞTIĞINDA VEYA IŞINLANDIĞINDA KAPIYI KAPAT
            if (isOpened)
            {
                // Animator'deki IsOpen şalterini indir (Kapıyı kapat)
                doorAnimator.SetBool(boolName, false);
                isOpened = false; // Kapı kapandı, artık tekrar açılabilir
            }
        }
    }
}