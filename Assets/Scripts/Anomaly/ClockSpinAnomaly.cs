using UnityEngine;

public class ClockSpinAnomaly : AnomalyBase
{
    [Header("Saat Parçaları")]
    public Transform secondHand; // sn objesini sürükle

    [Header("Dönüş Ayarları")]
    public float spinSpeed = 500f; 
    [Tooltip("Dönüşün gerçekleşeceği eksen. Genelde Z eksenidir (0, 0, 1)")]
    public Vector3 rotationAxis = new Vector3(0, 0, 1);

    private Quaternion originalRot;
    private bool isSpinning = false;

    private void Awake()
    {
        // Saniyenin başlangıç açısını kaydet
        if (secondHand != null) originalRot = secondHand.localRotation;
    }

    private void Update()
    {
        // Anomali aktifse saniyeyi sürekli döndür
        if (isSpinning && secondHand != null)
        {
            secondHand.Rotate(rotationAxis * spinSpeed * Time.deltaTime, Space.Self);
        }
    }

    public override void ActivateAnomaly()
    {
        isSpinning = true;
    }

    public override void ResetAnomaly()
    {
        isSpinning = false;
        // Tur sıfırlandığında saniyeyi başlangıç pozisyonuna geri sabitle
        if (secondHand != null) secondHand.localRotation = originalRot;
    }
}