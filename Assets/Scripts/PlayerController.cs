using UnityEngine;
using TMPro;

[RequireComponent(typeof(CharacterController))] 
public class PlayerController : MonoBehaviour
{
    [Header("Hareket Ayarları")]
    [SerializeField] private float walkSpeed = 3.0f; 
    [SerializeField] private float runSpeed = 5.0f;  
    [SerializeField] private float gravity = -9.81f; 

    [Header("Kamera Ayarları")]
    [SerializeField] private Transform playerCamera; 
    [SerializeField] private float mouseSensitivity = 100f; 

    [Header("Etkileşim ve UI Ayarları")]
    [SerializeField] private float interactionDistance = 3f; 
    [SerializeField] private GameObject crosshairUI; 
    [SerializeField] private TMP_Text interactionTextUI; 

    private float xRotation = 0f;
    private CharacterController controller;
    private Vector3 velocity;
        public bool canMove = true;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        Cursor.lockState = CursorLockMode.Locked;
    }

    public void ToggleInteractionUI(bool isActive)
    {
        crosshairUI.SetActive(isActive);
        interactionTextUI.gameObject.SetActive(false); 
    }

    void Update()
    {
        // 1. FARE HAREKETİ: Her zaman serbest
        MouseLook();

        // 2. YERÇEKİMİ VE ZEMİN KONTROLÜ: 
        // canMove'dan bağımsız olarak HER ZAMAN çalışmalı ki yere gömülmeyesin!
        ApplyGravity();

        // 3. YÜRÜME VE ETKİLEŞİM: Sadece kilit açıkken çalışır
        if (canMove)
        {
            Move();
            HandleInteraction();
        }
    }

    private void ApplyGravity()
    {
        // Yere değiyorsak biriken yerçekimini sıfırla
        if (controller.isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        // Yerçekimini uygula
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }

    private void Move()
    {
        // WASD Girdilerini Al
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        bool isRunning = Input.GetKey(KeyCode.LeftShift);
        float currentSpeed = isRunning ? runSpeed : walkSpeed;

        // Karakterin baktığı yöne doğru yatay hareket
        Vector3 move = transform.right * x + transform.forward * z;
        controller.Move(move * currentSpeed * Time.deltaTime);
    }

    private void MouseLook()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        playerCamera.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        transform.Rotate(Vector3.up * mouseX);
    }

    // private void Move()
    // {
    //     if (controller.isGrounded && velocity.y < 0)
    //     {
    //         velocity.y = -2f;
    //     }

    //     float x = Input.GetAxis("Horizontal");
    //     float z = Input.GetAxis("Vertical");

    //     bool isRunning = Input.GetKey(KeyCode.LeftShift);
    //     float currentSpeed = isRunning ? runSpeed : walkSpeed;

    //     Vector3 move = transform.right * x + transform.forward * z;
    //     controller.Move(move * currentSpeed * Time.deltaTime);

    //     velocity.y += gravity * Time.deltaTime;
    //     controller.Move(velocity * Time.deltaTime);
    // }

    private void HandleInteraction()
    {
        if (!crosshairUI.activeSelf) return;

        RaycastHit hit;
        if (Physics.SphereCast(playerCamera.position, 0.3f, playerCamera.forward, out hit, interactionDistance))
        {
            if (hit.collider.CompareTag("Interactable"))
            {
                interactionTextUI.gameObject.SetActive(true); 
                
                if (Input.GetKeyDown(KeyCode.E))
                {
                    hit.collider.GetComponent<InteractableObject>()?.Interact();
                }
            }
            else
            {
                interactionTextUI.gameObject.SetActive(false); 
            }
        }
        else
        {
            interactionTextUI.gameObject.SetActive(false); 
        }
    }
}