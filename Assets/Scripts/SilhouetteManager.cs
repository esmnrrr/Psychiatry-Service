using UnityEngine;

public class SilhouetteManager : MonoBehaviour
{
    [Header("Ayarlar")]
    public Transform player;
    public float baseDistance = 15f; // Başlangıçta kaç metre arkada olacak
    public float approachStep = 4f;  // Her hatada kaç metre yaklaşacak

    private int wrongCount = 0; // O leveldeki hata sayısı

    private void Start()
    {
        // OBSERVER PATTERN: GameManager'daki 'Yanlış Karar' sinyaline abone oluyoruz!
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnWrongDecision += HandleWrongDecision;
        }
    }

    private void OnDestroy()
    {
        // Obje silinirken abonelikten çık (Hafıza sızıntısını önler)
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnWrongDecision -= HandleWrongDecision;
        }
    }

    // CorridorManager her ışınlanma yaptığında bu fonksiyonu çağıracak
    public void RepositionBehindPlayer(Transform startPoint)
    {
        // 1. DOĞRU MATEMATİK: Uzaktan başla (15m), hata yaptıkça mesafeyi azalt (yaklaş)!
        // 0 Hata = 15 metre, 1 Hata = 11 metre, 2 Hata = 7 metre.
        float currentDistance = baseDistance - (wrongCount * approachStep); 

        // Güvenlik: Canan en fazla 2 metre dibine kadar girebilsin (içinden geçmesin)
        currentDistance = Mathf.Max(currentDistance, 2f);

        // 2. Yönü yere paralel hale getir
        Vector3 flatForward = startPoint.forward;
        flatForward.y = 0; 
        flatForward.Normalize();
        
        // 3. Pozisyonu uygula
        Vector3 spawnPos = startPoint.position + (flatForward * currentDistance);
        
        spawnPos.y = startPoint.position.y; 
        transform.position = spawnPos;
        
        // 4. Silüet her zaman oyuncuya (sana) baksın
        Vector3 lookPos = player.position;
        lookPos.y = transform.position.y; 
        transform.LookAt(lookPos);
    }

    private void HandleWrongDecision()
    {
        wrongCount++;
        Debug.Log("Silüet yaklaşıyor! Hata sayısı: " + wrongCount + "/3");

        if (wrongCount >= 3)
        {
            TriggerJumpScare();
        }
    }

    private void TriggerJumpScare()
    {
        Debug.Log("👻 JUMP SCARE! Silüet seni yakaladı! Run sıfırlanıyor...");
        
        // Sadece sayacı sıfırla. Işınlanmayı CorridorManager kendisi yapacak.
        wrongCount = 0; 
        GameManager.Instance.correctDecisionCount = 0; 
        
        // NOT: İlerleyen aşamalarda buraya ekrana fırlayan korkunç bir yüz ve çığlık sesi kodu eklenecektir!
    }

    // Yeni level'e geçildiğinde sayacı sıfırlamak için
    public void ResetMistakes()
    {
        wrongCount = 0;
    }
}