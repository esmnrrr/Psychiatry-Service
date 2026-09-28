using UnityEngine;
using System.Collections;

public class SlipAndFallAnomaly : AnomalyBase
{
    [Header("Düşme Ayarları")]
    public AudioSource slipSound; // Kayma/Düşme sesi
    public Transform playerCamera; // Oyuncunun kamerası

    private Collider triggerZone;
    private bool isTriggered = false;

    private void Awake()
    {
        triggerZone = GetComponent<Collider>();
        if (triggerZone != null) triggerZone.enabled = false; // Başlangıçta tuzağı kapalı tut
    }

    public override void ActivateAnomaly()
    {
        if (triggerZone != null) triggerZone.enabled = true; // Anomali seçildiğinde tuzağı aktif et
        isTriggered = false;
    }

    public override void ResetAnomaly()
    {
        if (triggerZone != null) triggerZone.enabled = false; // Tur bittiğinde tuzağı kapat
        isTriggered = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!isTriggered && other.CompareTag("Player") && triggerZone.enabled)
        {
            StartCoroutine(FallRoutine());
        }
    }

    private IEnumerator FallRoutine()
    {
        isTriggered = true;
        if (slipSound != null) slipSound.Play();

        // 1. Kamerayı 45 derece yana yatırarak düşme hissi ver
        float elapsed = 0f;
        Quaternion originalRot = playerCamera.localRotation;
        Quaternion fallRot = originalRot * Quaternion.Euler(0, 0, 45f); 

        while (elapsed < 0.2f)
        {
            playerCamera.localRotation = Quaternion.Slerp(originalRot, fallRot, elapsed / 0.2f);
            elapsed += Time.deltaTime;
            yield return null;
        }

        // 2. Yerde kısa bir süre bekle
        yield return new WaitForSeconds(1.5f); 

        // 3. Kamerayı eski haline getir (Ayağa kalkış)
        elapsed = 0f;
        while (elapsed < 0.5f)
        {
            playerCamera.localRotation = Quaternion.Slerp(fallRot, originalRot, elapsed / 0.5f);
            elapsed += Time.deltaTime;
            yield return null;
        }
        playerCamera.localRotation = originalRot;
    }
}