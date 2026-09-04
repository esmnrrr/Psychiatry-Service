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
    private bool canInteract = false; // UI'a bağımlı olmak yerine State kullanıyoruz

    void Start()
    {
        controller = GetComponent<CharacterController>();
        Cursor.lockState = CursorLockMode.Locked;
    }

    public void ToggleInteractionUI(bool isActive)
    {
        canInteract = isActive;
        crosshairUI.SetActive(isActive);
        if (!isActive) interactionTextUI.gameObject.SetActive(false); 
    }

    void Update()
    {
        MouseLook();
        ApplyGravity(); // Yerçekimi her zaman çalışmalı

        if (canMove)
        {
            Move();
            HandleInteraction();
        }
    }

    private void ApplyGravity()
    {
        if (controller.isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }

    private void Move()
    {
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        bool isRunning = Input.GetKey(KeyCode.LeftShift);
        float currentSpeed = isRunning ? runSpeed : walkSpeed;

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

    private void HandleInteraction()
    {
        if (!canInteract) return; // Sadece izin verildiğinde Raycast at (Performans artışı)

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