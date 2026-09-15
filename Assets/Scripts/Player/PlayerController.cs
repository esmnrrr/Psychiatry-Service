using UnityEngine;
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

    private float xRotation = 0f;
    private CharacterController controller;
    private Vector3 velocity;
    
    public bool canMove = true;
    void Start()
    {
        controller = GetComponent<CharacterController>();
        Cursor.lockState = CursorLockMode.Locked;

        LoadSettings(); // Ayarları yükle
    }

    public void LoadSettings()
    {
        float savedSensitivity = PlayerPrefs.GetFloat("MouseSensitivity", 2f);
        mouseSensitivity = savedSensitivity * 50f;
    }

    void Update()
    {
        MouseLook();
        ApplyGravity(); // Yerçekimi her zaman çalışmalı

        if (canMove)
        {
            Move();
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
}