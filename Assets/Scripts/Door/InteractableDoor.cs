using UnityEngine;

public class InteractableDoor : MonoBehaviour
{
    [Header("Kapı Ayarları")]
    [SerializeField] private Animator doorAnimator;
    [SerializeField] private string animBoolName = "IsOpen";
    [SerializeField] private string animDirName = "OpenForward";
    
    [Header("Arayüz")]
    [SerializeField] private GameObject crosshairPrompt; // "E'ye bas" UI'ı

    private bool isOpen = false;
    private bool isLocked = false; // Sarı çizgiye basınca kapının kilitlenmesini sağlar
    private bool playerInRange = false;
    private Transform playerTransform;

    private void Awake()
    {
        // Oyuncuyu sahne başlarken bulup hafızaya alıyoruz
        playerTransform = GameObject.FindGameObjectWithTag("Player").transform;
    }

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
        // Oyuncu kapının önünde mi arkasında mı matematiği
        Vector3 dirToPlayer = (playerTransform.position - transform.position).normalized;
        float dotProduct = Vector3.Dot(transform.forward, dirToPlayer);

        // dotProduct pozitifse oyuncu kapının önündedir (Z ekseninin baktığı yönde)
        // Oyuncu öndeyse kapı geriye doğru (-Z) açılsın, arkadaysa ileriye (+Z) açılsın.
        bool pushForward = dotProduct < 0; 

        // Önce kapının hangi yöne açılacağını Animator'a bildir
        doorAnimator.SetBool(animDirName, pushForward);

        // Sonra kapıyı aç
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