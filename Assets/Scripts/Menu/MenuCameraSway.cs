using UnityEngine;

public class MenuCameraSway : MonoBehaviour
{
    [Header("CCTV Ayarları")]
    [Tooltip("Kameranın merkezden sağa ve sola kaç derece döneceği (Örn: 10)")]
    public float panAngle = 10f; 
    [Tooltip("Dönüş motorunun hızı (Çok yavaş ve sabit olmalı)")]
    public float panSpeed = 0.5f;

    private Quaternion startRot;

    void Start()
    {
        // Başlangıç açısını hafızaya al (Kamera asla yerinden kıpırdamayacak)
        startRot = transform.rotation;
    }

    void Update()
    {
        // Sinüs dalgası ile sadece Y ekseninde (sağ-sol) mekanik tarama hareketi
        float yRotation = Mathf.Sin(Time.time * panSpeed) * panAngle;
        
        // Sadece rotasyonu güncelliyoruz, transform.position tamamen sabit!
        transform.rotation = startRot * Quaternion.Euler(0, yRotation, 0);
    }
}