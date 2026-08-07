using UnityEngine;

[RequireComponent(typeof(CharacterController))] // Char da CharacterController bileþeni yoksa otomatik ekler
public class PlayerController : MonoBehaviour
{
    [Header("Hareket Ayarlarý")]
    [SerializeField] private float walkSpeed = 3.0f; // Normal yürüme hýzý
    [SerializeField] private float runSpeed = 5.0f;  // Koþma hýzý
    [SerializeField] private float gravity = -9.81f; // Yerçekimi kuvveti

    [Header("Kamera Ayarlarý")]
    [SerializeField] private Transform playerCamera; // Oyuncunun içindeki kamera
    [SerializeField] private float mouseSensitivity = 100f; // Fare hassasiyeti

    private float xRotation = 0f;
    private CharacterController controller;
    private Vector3 velocity;

    void Start()
    {
        controller = GetComponent<CharacterController>();

        Cursor.lockState = CursorLockMode.Locked;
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

        // Yukarý/aþaðý bakma iþlemini hesapla ve 90 derecelik açýyla sýnýrla 
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        // Kamerayý yukarý/aþaðý döndür
        playerCamera.localRotation = Quaternion.Euler(xRotation, 0f, 0f);

        // Karakterin tüm bedenini saða/sola döndür
        transform.Rotate(Vector3.up * mouseX);
    }

    private void Move()
    {
        // Yere deðiyorsak ve yerçekimi ivmesi birikmiþse, onu sýfýrla
        if (controller.isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        // WASD Girdilerini Al
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        // Shift tuþuna basýlý tutuluyorsa koþma hýzýný, yoksa yürüme hýzýný kullan 
        bool isRunning = Input.GetKey(KeyCode.LeftShift);
        float currentSpeed = isRunning ? runSpeed : walkSpeed;

        // Karakterin baktýðý yöne doðru hareket vektörünü oluþtur
        Vector3 move = transform.right * x + transform.forward * z;
        controller.Move(move * currentSpeed * Time.deltaTime);

        // Yerçekimini uygula
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }

    private void HandleInteraction()
    {
        // E tuþuna basýldýðýnda tetiklenir 
        if (Input.GetKeyDown(KeyCode.E))
        {
            Debug.Log("Etkileþim tuþuna (E) basýldý!");
            // simdilik debug attim sonra buraya etkileþim kodunu ekleyeceðim
        }
    }
}