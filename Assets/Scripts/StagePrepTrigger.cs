using UnityEngine;

public class StagePrepTrigger : MonoBehaviour
{
    [Tooltip("Bu trigger ileri yolda mı? (C için true, B için false)")]
    public bool isForwardDirection;
    
    [Tooltip("Oyuncu geçtikten sonra kilitlenecek arkadaki kapı")]
    public GameObject doorToLock; 
    
    private bool hasTriggeredThisLoop = false;

    private void OnEnable() => GameEvents.OnPlayerTeleported += ResetTrigger;
    private void OnDisable() => GameEvents.OnPlayerTeleported -= ResetTrigger;

    private void OnTriggerEnter(Collider other)
    {
        if (hasTriggeredThisLoop || !other.CompareTag("Player")) return;

        CharacterController cc = other.GetComponent<CharacterController>();
        // Sadece doğru yöne yürüyorsa çalış
        if (cc != null && Vector3.Dot(cc.velocity.normalized, transform.forward) > 0.1f)
        {
            hasTriggeredThisLoop = true;
            
            // 1. Oyuncunun arkasındaki kapıyı kapat (Görüş alanını kes)
            if (doorToLock != null) doorToLock.GetComponent<InteractableDoor>().ForceCloseAndLock();

            // 2. Ana beyne sinyal yolla: "Oyuncu kör noktada, sahneyi değiştir!"
            GameEvents.OnStagePrepEntered?.Invoke(isForwardDirection);
        }
    }

    private void ResetTrigger() => hasTriggeredThisLoop = false;
}