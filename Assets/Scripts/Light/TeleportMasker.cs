using UnityEngine;

public class TeleportMasker : MonoBehaviour
{
    [Header("Hedef Lambalar")]
    [Tooltip("Sadece bu tetikleyicinin üstündeki ve ışınlanacağı yerdeki florasanları ekle.")]
    public LightFlicker[] boundaryLights;

    [Header("Maskeleme Süresi")]
    public float blackoutDuration = 0.5f;

    [Header("Ses Efekti")]
    public AudioSource teleportFlickerAudio;

    private void OnEnable() => GameEvents.OnPlayerTeleported += MaskTeleportIllusion;
    private void OnDisable() => GameEvents.OnPlayerTeleported -= MaskTeleportIllusion;

    private void MaskTeleportIllusion()
    {
        if (boundaryLights == null || boundaryLights.Length == 0) return;

        if (teleportFlickerAudio != null) teleportFlickerAudio.Play();

        foreach (var light in boundaryLights)
        {
            if (light != null)
            {
                // Lambanın o anki State'ini ezip zorla karanlık rutinine sokuyoruz
                light.ExecuteTeleportBlackout(blackoutDuration);
            }
        }
    }
}