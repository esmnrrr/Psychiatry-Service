using UnityEngine;
using UnityEngine.Events; // Manager'a haber vermek için ekledik

public class DoorController : MonoBehaviour
{
    [Header("Ayarlar")]
    public Animator doorAnimator; 
    public string boolName = "IsOpen"; 
    
    [Header("Karar Verildiğinde Ne Olsun?")]
    public UnityEvent onDoorOpened; // E'ye basıldığında CorridorManager'ı tetikleyecek

    private bool isPlayerNear = false;
    private bool isOpened = false; 

    void Update()
    {
        if (isPlayerNear && !isOpened && Input.GetKeyDown(KeyCode.E))
        {
            OpenDoor();
        }
    }

    private void OpenDoor()
    {
        isOpened = true;
        doorAnimator.SetBool(boolName, true); 
        
        // CORRIDOR MANAGER'A HABER VER! (Karar hafızaya alınsın)
        onDoorOpened.Invoke(); 
        
        PlayerController pc = FindAnyObjectByType<PlayerController>();
        if(pc != null) pc.ToggleInteractionUI(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !isOpened)
        {
            isPlayerNear = true;
            PlayerController pc = other.GetComponent<PlayerController>();
            if(pc != null) pc.ToggleInteractionUI(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerNear = false;
            PlayerController pc = other.GetComponent<PlayerController>();
            if(pc != null) pc.ToggleInteractionUI(false);
            
            // OYUNCU UZAKLAŞINCA KAPIYI KAPAT
            if (isOpened)
            {
                doorAnimator.SetBool(boolName, false);
                isOpened = false; 
            }
        }
    }
}