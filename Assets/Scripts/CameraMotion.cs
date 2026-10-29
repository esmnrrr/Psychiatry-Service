using UnityEngine;

public class CameraMotion : MonoBehaviour
{
    private CharacterController characterController;
    private Vector3 localPos;

    [Header("Headbobbing Settings")]
    [SerializeField] private bool enableHeadbob = true;
    [SerializeField] private float bobFrequency = 5.0f;
    [SerializeField] private float bobAmplitude = 0.05f;
    [SerializeField] private float runMultiplier = 1.5f;

    [Header("Camera Sway Settings")]
    [SerializeField] private bool enableSway = true;
    [SerializeField] private float swaySmooth = 4.0f;
    [SerializeField] private float swayMultiplier = 2.0f;

    private float timer = 0.0f;

    void Start()
    {
        // Karakterin üzerindeki Controller'ı ve kameranın ilk lokal pozisyonunu alıyoruz
        characterController = GetComponentInParent<CharacterController>();
        localPos = transform.localPosition;
    }

    void Update()
    {
        if (!characterController) return;

        // Karakter hareket ediyor mu ve yerde mi kontrolü
        bool isMoving = characterController.isGrounded && characterController.velocity.magnitude > 0.1f;
        bool isRunning = Input.GetKey(KeyCode.LeftShift) && isMoving;

        if (enableHeadbob)
        {
            HeadBobMotion(isMoving, isRunning);
        }

        if (enableSway)
        {
            CameraTiltSway();
        }
    }

    private void HeadBobMotion(bool isMoving, bool isRunning)
    {
        if (!isMoving)
        {
            // Duruyorsa kamerayı yavaşça merkezine geri getir
            timer = 0;
            transform.localPosition = Vector3.Lerp(transform.localPosition, localPos, Time.deltaTime * 6f);
            return;
        }

        // Koşarken headbob hızını artır
        float currentFrequency = isRunning ? bobFrequency * runMultiplier : bobFrequency;
        float currentAmplitude = isRunning ? bobAmplitude * 1.2f : bobAmplitude;

        timer += Time.deltaTime * currentFrequency;

        // Sinüs dalgası ile insansı bir adım atma sarsıntısı yaratıyoruz
        Vector3 targetPos = localPos;
        targetPos.y += Mathf.Sin(timer) * currentAmplitude;
        targetPos.x += Mathf.Cos(timer / 2f) * (currentAmplitude * 0.5f); // Sağa sola hafif salınım

        transform.localPosition = Vector3.Lerp(transform.localPosition, targetPos, Time.deltaTime * 10f);
    }

    // private void CameraTiltSway()
    // {
    //     // Fare hareketine göre kameraya hafif bir eğilme (tilt) efekti veriyoruz
    //     float mouseX = Input.GetAxis("Mouse X") * swayMultiplier;
    //     float mouseY = Input.GetAxis("Mouse Y") * swayMultiplier;

    //     Quaternion targetRotation = Quaternion.Euler(
    //         transform.localRotation.eulerAngles.x - mouseY,
    //         transform.localRotation.eulerAngles.y + mouseX,
    //         -mouseX // Sağa sola dönerken kameranın hafifçe yatarak dönmesi
    //     );

    //     transform.localRotation = Quaternion.Slerp(transform.localRotation, targetRotation, Time.deltaTime * swaySmooth);
    // }

    private void CameraTiltSway()
    {
        float mouseX = Input.GetAxis("Mouse X") * swayMultiplier;
        float mouseY = Input.GetAxis("Mouse Y") * swayMultiplier;

        // Z eksenini (yatma) mouseX'in TERSİNE göre ayarla.
        // X eksenini (yukarı/aşağı bakma eğimi) istersen ekleyebilirsin ama genelde sway için sadece Z yeterlidir.
        Quaternion targetRotation = Quaternion.Euler(0f, 0f, -mouseX);

        transform.localRotation = Quaternion.Slerp(transform.localRotation, targetRotation, Time.deltaTime * swaySmooth);
    }
}