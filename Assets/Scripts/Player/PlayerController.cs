using UnityEngine;
using System.Collections;
[RequireComponent(typeof(CharacterController))] 
public class PlayerController : MonoBehaviour
{
    [Header("Hareket Ayarları")]
    [SerializeField] private float walkSpeed = 3.0f; 
    [SerializeField] private float crouchSpeed = 1.5f; 
    [SerializeField] private float gravity = -9.81f; 

    [Header("Eğilme Ayarları (Crouch)")]
    [Tooltip("Eğildiğinde karakterin fiziksel boyutu (Normali 1.8)")]
    [SerializeField] private float crouchHeight = 1.0f; 
    [SerializeField] private float crouchTransitionSpeed = 8f; 

    [Header("Kamera Ayarları")]
    [SerializeField] private Transform playerCamera; 
    [SerializeField] private float mouseSensitivity = 100f; 

    private float xRotation = 0f;
    private CharacterController controller;
    private CapsuleCollider capsuleCollider;
    private Vector3 velocity;
    
    // GÖRSELDEN ALINAN SABİT ORİJİNAL DEĞERLER
    private float standingHeight = 1.8f;
    private Vector3 standingCenter = Vector3.zero;
    
    private float originalCameraPosY;
    private bool isCrouching = false;
    
    // YENİ: Kusursuz senkronizasyon için tek bir oran kullanacağız (0 ile 1 arası)
    private float crouchPercent = 0f;

    public bool canMove = true;
    
    void Start()
    {
        controller = GetComponent<CharacterController>();
        capsuleCollider = GetComponent<CapsuleCollider>(); 
        Cursor.lockState = CursorLockMode.Locked;

        if (playerCamera != null)
        {
            originalCameraPosY = playerCamera.localPosition.y;
        }

        LoadSettings(); 
    }

    public void LoadSettings()
    {
        float savedSensitivity = PlayerPrefs.GetFloat("MouseSensitivity", 2f);
        mouseSensitivity = savedSensitivity * 50f;
    }

    void Update()
    {
        MouseLook();

        if (canMove)
        {
            // 1. ÖNCE fiziksel boyutu ve kamerayı ayarla
            HandleCrouch(); 
            
            // 2. SONRA yerçekimi ve hareketi hesaplaıp uygula
            ApplyMovementAndGravity(); 
        }
        else
        {
            // Sadece hareket edemiyorken yerçekimi çalışsın
            ApplyMovementAndGravity(true); 
        }
    }

    private void ApplyMovementAndGravity(bool gravityOnly = false)
    {
        // Y ekseni (Yerçekimi)
        if (controller.isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }
        velocity.y += gravity * Time.deltaTime;

        Vector3 finalMove = Vector3.zero;

        // X ve Z ekseni (Yürüme)
        if (!gravityOnly)
        {
            float x = Input.GetAxis("Horizontal");
            float z = Input.GetAxis("Vertical");
            
            // isCrouching değişkeni artık HandleCrouch içinde belirlenmeli
            float currentSpeed = isCrouching ? crouchSpeed : walkSpeed;
            finalMove = transform.right * x + transform.forward * z;
            finalMove *= currentSpeed;
        }

        // Yerçekimini de nihai harekete ekle
        finalMove.y = velocity.y;

        // 3. EN SON CharacterController'ı tek seferde hareket ettir.
        // Frame başına birden fazla controller.Move() çağırmak titremeyi artırır.
        controller.Move(finalMove * Time.deltaTime);
    }

    private void HandleCrouch()
    {
        isCrouching = Input.GetKey(KeyCode.LeftControl); // Input'u buraya taşıdık

        float targetPercent = isCrouching ? 1f : 0f;
        crouchPercent = Mathf.Lerp(crouchPercent, targetPercent, Time.deltaTime * crouchTransitionSpeed);

        float currentHeight = Mathf.Lerp(standingHeight, crouchHeight, crouchPercent);
        controller.height = currentHeight;

        float heightDiff = standingHeight - currentHeight;
        controller.center = standingCenter - new Vector3(0, heightDiff / 2f, 0);

        if (playerCamera != null)
        {
            float targetCamY = originalCameraPosY - heightDiff;
            Vector3 camPos = playerCamera.localPosition;
            camPos.y = targetCamY; 
            playerCamera.localPosition = camPos;
        }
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

    // =========================================================================
    // YENİ EKLENEN BÖLÜM: PÜRÜZSÜZ (SEAMLESS) IŞINLANMA SİSTEMİ
    // =========================================================================

    public void TeleportRelative(Transform fromTrigger, Transform toTarget)
    {
        StartCoroutine(TeleportRoutine(fromTrigger, toTarget));
    }

    private IEnumerator TeleportRoutine(Transform fromTrigger, Transform toTarget)
    {
        // 1-FRAME YIRTILMASINI ÖNLER: Kameranın o anki kareyi çizmesini bekle
        yield return new WaitForEndOfFrame();

        if (controller != null) controller.enabled = false;
        
        velocity = Vector3.zero; // İvmeyi sıfırla (Kamera sarsıntısını önler)
        
        // Scale'den bağımsız (Kusursuz) Göreli Pozisyonlama
        Vector3 worldOffset = transform.position - fromTrigger.position;
        Vector3 localOffset = Quaternion.Inverse(fromTrigger.rotation) * worldOffset;
        
        Vector3 finalPosition = toTarget.position + (toTarget.rotation * localOffset);
        Quaternion finalRotation = toTarget.rotation * Quaternion.Inverse(fromTrigger.rotation) * transform.rotation;
        
        transform.position = finalPosition;
        transform.rotation = finalRotation;
        
        Physics.SyncTransforms(); // Fiziği anında yeni konuma sabitle
        
        if (controller != null) controller.enabled = true;
    }
}