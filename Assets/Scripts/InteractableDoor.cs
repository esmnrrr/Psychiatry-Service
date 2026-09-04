using UnityEngine;

public class InteractableDoor : MonoBehaviour
{
    [Header("Kapı Ayarları")]
    [SerializeField] private Animator doorAnimator;
    [SerializeField] private string animBoolName = "IsOpen";
    
    [Header("Arayüz")]
    [SerializeField] private GameObject crosshairPrompt; // "E'ye bas" UI'ı

    private bool isOpen = false;
    private bool isLocked = false; // Sarı çizgiye basınca kapının kilitlenmesini sağlar
    private bool playerInRange = false;

    private void OnEnable()
    {
        // Gözlemci (Observer): Oyuncu başarıyla ışınlandığında kapıların kilidini otomatik aç
        GameEvents.OnPlayerTeleported += UnlockDoor;
    }

    private void OnDisable()
    {
        GameEvents.OnPlayerTeleported -= UnlockDoor;
    }

    private void Update()
    {
        // Kapı kilitli DEĞİLSE, kapalıysa, oyuncu menzildeyse ve E'ye basarsa
        if (playerInRange && !isOpen && !isLocked && Input.GetKeyDown(KeyCode.E))
        {
            OpenDoor();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        
        playerInRange = true;
        // Sadece kilitli değilse E yazısını göster
        if (!isOpen && !isLocked) crosshairPrompt.SetActive(true);
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        
        playerInRange = false;
        crosshairPrompt.SetActive(false);

        // Oyuncu uzaklaştığında kapıyı kapat
        if (isOpen) CloseDoor();
    }

    private void OpenDoor()
    {
        isOpen = true;
        doorAnimator.SetBool(animBoolName, true);
        crosshairPrompt.SetActive(false);
    }

    private void CloseDoor()
    {
        isOpen = false;
        doorAnimator.SetBool(animBoolName, false);
    }

    // --- SİSTEMİN KULLANACAĞI FONKSİYONLAR ---

    // Bu fonksiyonu StagePrepTrigger (Sarı Çizgi) çağıracak!
    public void ForceCloseAndLock()
    {
        isLocked = true;
        CloseDoor();
        crosshairPrompt.SetActive(false);
    }

    // Oyuncu Mor Zar'dan ışınlanıp yeni döngüye girdiğinde Event ile otomatik çalışır
    private void UnlockDoor()
    {
        isLocked = false;
    }
}