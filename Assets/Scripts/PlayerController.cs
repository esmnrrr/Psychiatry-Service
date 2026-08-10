using UnityEngine;
using TMPro;

[RequireComponent(typeof(CharacterController))] // Char da CharacterController bile�eni yoksa otomatik ekler
public class PlayerController : MonoBehaviour
{
    [Header("Hareket Ayarlar�")]
    [SerializeField] private float walkSpeed = 3.0f; // Normal y�r�me h�z�
    [SerializeField] private float runSpeed = 5.0f;  // Ko�ma h�z�
    [SerializeField] private float gravity = -9.81f; // Yer�ekimi kuvveti

    [Header("Kamera Ayarlar�")]
    [SerializeField] private Transform playerCamera; // Oyuncunun i�indeki kamera
    [SerializeField] private float mouseSensitivity = 100f; // Fare hassasiyeti

    [Header("Etkileşim ve UI Ayarları")]
    [SerializeField] private float interactionDistance = 3f; // Etkileşim mesafesi
    [SerializeField] private GameObject crosshairUI; // Ekranın ortasındaki nokta
    [SerializeField] private TMP_Text interactionTextUI; // Etkileşime Geç yazısı

    private float xRotation = 0f;
    private CharacterController controller;
    private Vector3 velocity;

    void Start()
    {
        controller = GetComponent<CharacterController>();

        Cursor.lockState = CursorLockMode.Locked;
    }

    // CorridorManager'dan çağrılacak UI açma/kapama fonksiyonu
    public void ToggleInteractionUI(bool isActive)
    {
        crosshairUI.SetActive(isActive);
        interactionTextUI.gameObject.SetActive(false); // Yazı her zaman kapalı başlar
    }

    void Update()
    {
        MouseLook();
        Move();
        HandleInteraction();
    }

    private void MouseLook()
    {
        // Farenin X ve Y eksenindeki hareketlerini klasik Input ile al
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        // Yukar�/a�a�� bakma i�lemini hesapla ve 90 derecelik a��yla s�n�rla 
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        // Kameray� yukar�/a�a�� d�nd�r
        playerCamera.localRotation = Quaternion.Euler(xRotation, 0f, 0f);

        // Karakterin t�m bedenini sa�a/sola d�nd�r
        transform.Rotate(Vector3.up * mouseX);
    }

    private void Move()
    {
        // Yere de�iyorsak ve yer�ekimi ivmesi birikmi�se, onu s�f�rla
        if (controller.isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        // WASD Girdilerini Al
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        // Shift tu�una bas�l� tutuluyorsa ko�ma h�z�n�, yoksa y�r�me h�z�n� kullan 
        bool isRunning = Input.GetKey(KeyCode.LeftShift);
        float currentSpeed = isRunning ? runSpeed : walkSpeed;

        // Karakterin bakt��� y�ne do�ru hareket vekt�r�n� olu�tur
        Vector3 move = transform.right * x + transform.forward * z;
        controller.Move(move * currentSpeed * Time.deltaTime);

        // Yer�ekimini uygula
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }

    private void HandleInteraction()
    {
        // Eğer crosshair aktif değilse (yani koridordaysak) hiç ışın yollama, yorma.
        if (!crosshairUI.activeSelf) return;

        RaycastHit hit;
        if (Physics.SphereCast(playerCamera.position, 0.3f, playerCamera.forward, out hit, interactionDistance))
        {
            // Eğer ışın etkileşime girilebilir bir objeye çarpıyorsa
            if (hit.collider.CompareTag("Interactable"))
            {
                interactionTextUI.gameObject.SetActive(true); // Yazıyı GÖSTER
                
                // Oyuncu E'ye basarsa etkileşimi tetikle
                if (Input.GetKeyDown(KeyCode.E))
                {
                    hit.collider.GetComponent<InteractableObject>()?.Interact();
                }
            }
            else
            {
                interactionTextUI.gameObject.SetActive(false); // Başka objeye bakıyorsa GİZLE
            }
        }
        else
        {
            interactionTextUI.gameObject.SetActive(false); // Boşluğa bakıyorsa GİZLE
        }
    }
}