using UnityEngine;

public class StagePrepTrigger : MonoBehaviour
{
    public bool isForwardDirection;
    public GameObject doorToLock; 
    
    private bool hasTriggeredThisLoop = false;

    private void OnEnable() => GameEvents.OnPlayerTeleported += ResetTrigger;
    private void OnDisable() => GameEvents.OnPlayerTeleported -= ResetTrigger;

    private void OnTriggerEnter(Collider other)
    {
        if (hasTriggeredThisLoop || !other.CompareTag("Player")) return;

        CharacterController cc = other.GetComponent<CharacterController>();
        if (cc != null)
        {
            // Yön kilidini test et (Çifte tetiklenmeyi engelleyen kısım)
            if (Vector3.Dot(cc.velocity.normalized, transform.forward) > 0.1f)
            {
                hasTriggeredThisLoop = true;
                Debug.Log($"<color=orange>[StagePrepTrigger]</color> {gameObject.name} tetiklendi! Yön: {(isForwardDirection ? "İleri" : "Geri")}");

                if (doorToLock != null) 
                {
                    doorToLock.GetComponent<InteractableDoor>().ForceCloseAndLock();
                    Debug.Log($"<color=orange>[StagePrepTrigger]</color> Oyuncunun arkasındaki kapı kilitlendi.");
                }

                Debug.Log("<color=orange>[StagePrepTrigger]</color> Sahneyi değiştirmesi için Ana Beyne (LoopStateController) emir veriliyor.");
                GameEvents.OnStagePrepEntered?.Invoke(isForwardDirection);
            }
            else
            {
                Debug.Log($"<color=gray>[StagePrepTrigger]</color> Oyuncu {gameObject.name} (Sarı Çizgi) içinden TERS yönde geçti. Pas geçiliyor (İkinci kez zar atılması engellendi).");
            }
        }
    }

    private void ResetTrigger() 
    {
        hasTriggeredThisLoop = false;
        Debug.Log($"<color=cyan>[StagePrepTrigger]</color> Yeni döngü başladı, {gameObject.name} tetiklenmeye hazır.");
    }
}