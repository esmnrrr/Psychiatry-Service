using UnityEngine;

public class TransportTrigger : MonoBehaviour
{
    [Tooltip("Işınlanılacak hedef nokta (Start Point)")]
    public Transform targetDestination;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // Hata önleyici kalkan
            if (targetDestination == null)
            {
                Debug.LogError($"[TransportTrigger] KRİTİK HATA: {gameObject.name} objesinin gideceği hedef (Target Destination) BOŞ! Lütfen Inspector'ı kontrol et.");
                return;
            }

            CharacterController cc = other.GetComponent<CharacterController>();
            if (cc != null)
            {
                // Yön Kilidi Kontrolü
                if (Vector3.Dot(cc.velocity.normalized, transform.forward) <= 0.1f)
                {
                    Debug.Log($"<color=yellow>[TransportTrigger]</color> Oyuncu {gameObject.name} zarına ters yönden girdi. Tetiklenme iptal edildi.");
                    return;
                }

                Debug.Log($"<color=magenta>[TransportTrigger]</color> Doğru yönden girildi! Oyuncu {targetDestination.name} noktasına ışınlanıyor...");

                // Vector3 relativePosition = transform.InverseTransformPoint(other.transform.position);
                // Quaternion relativeRotation = targetDestination.rotation * Quaternion.Inverse(transform.rotation);

                // cc.enabled = false;
                // other.transform.position = targetDestination.TransformPoint(relativePosition);
                // other.transform.rotation = relativeRotation * other.transform.rotation;
                // Physics.SyncTransforms();
                // cc.enabled = true;

                // Debug.Log("<color=green>[TransportTrigger]</color> Işınlanma Bitti! Kapı kilitlerini açması için sinyal gönderiliyor.");
                // GameEvents.OnPlayerTeleported?.Invoke();

                // Işınlanma işlemini PlayerController'ın içindeki o kusursuz (yırtılma önleyici) Coroutine fonksiyonuna paslıyoruz.
                PlayerController pController = other.GetComponent<PlayerController>();
                if (pController != null)
                {
                    pController.TeleportRelative(transform, targetDestination);

                    Debug.Log("<color=green>[TransportTrigger]</color> Işınlanma Bitti! Kapı kilitlerini açması için sinyal gönderiliyor.");
                    GameEvents.OnPlayerTeleported?.Invoke();
                }
            }
        }
    }
}