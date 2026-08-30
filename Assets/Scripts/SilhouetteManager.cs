using UnityEngine;
using System.Collections;

public class SilhouetteManager : MonoBehaviour
{
    [Header("Ayarlar")]
    public Transform player;
    public float baseDistance = 15f; // Başlangıçta kaç metre arkada olacak
    public float approachStep = 4f;  // Her hatada kaç metre yaklaşacak

    [Header("Jump Scare Ekranı")]
    public GameObject jumpScareImage; // Canvas'taki gizli resmi buraya sürükleyeceğiz

    private int wrongCount = 0; // O leveldeki hata sayısı
    private int currentFatalMistake = 3; // O anki tur için belirlenen eşik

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

        ParticleSystem[] particles = GetComponentsInChildren<ParticleSystem>();
        foreach(ParticleSystem ps in particles)
        {
            ps.Clear(); // Uzayan bozuk parçacıkları siler
            ps.Play();  // Efekti baştan başlatır
        }

        // 5. Eğer hata sayısı eşik değerine ulaştıysa jump scare başlat
        if (wrongCount >= currentFatalMistake)
        {
            StartCoroutine(JumpScareRoutine());
        }
    }

    private void HandleWrongDecision()
    {
        wrongCount++;
        Debug.Log("Silüet yaklaşıyor! Hata sayısı: " + wrongCount + "/" + currentFatalMistake);
    }

    private void TriggerJumpScare()
    {
        Debug.Log("👻 JUMP SCARE! Silüet seni yakaladı! Run sıfırlanıyor...");
        
        // Sadece sayacı sıfırla. Işınlanmayı CorridorManager kendisi yapacak.
        wrongCount = 0; 
        GameManager.Instance.correctDecisionCount = 0; 
    }

    private IEnumerator JumpScareRoutine()
    {
        PlayerController pController = player.GetComponent<PlayerController>(); 
        
        // YENİ SİSTEM: Scripti tamamen KAPATMIYORUZ, sadece yürüme/etkileşim kilidini açıyoruz!
        if (pController != null) pController.canMove = false; 

        // 1. ÜZERİNE KAYMA AŞAMASI
        float elapsed = 0f;
        float duration = 0.8f; 
        Vector3 startPos = transform.position;

        while (elapsed < duration)
        {
            float t = elapsed / duration;
            float shakeX = Random.Range(-0.05f, 0.05f);
            float floatY = Mathf.Sin(elapsed * 30f) * 0.1f; 

            // Canan'ın hedefinin yüksekliğini kendi yüksekliğine (zemine) sabitliyoruz
            Vector3 targetPlayerPos = player.position;
            targetPlayerPos.y = startPos.y; 

            Vector3 targetPos = Vector3.Lerp(startPos, targetPlayerPos, t);
            transform.position = targetPos + new Vector3(shakeX, floatY, 0);
            
            Vector3 lookPos = player.position;
            lookPos.y = transform.position.y;
            transform.LookAt(lookPos);

            elapsed += Time.deltaTime;
            yield return null; 
        }

        // 2. JUMP SCARE ANI
        if (jumpScareImage != null) jumpScareImage.SetActive(true);
        yield return new WaitForSeconds(1f); 
        
        // 3. SIFIRLAMA VE TEMİZLİK
        if (jumpScareImage != null) jumpScareImage.SetActive(false); 
        
        wrongCount = 0; 
        if (GameManager.Instance != null) GameManager.Instance.correctDecisionCount = 0;

        transform.position = new Vector3(0, -1000f, 0); 

        // OYUNCUYU SERBEST BIRAK
        if (pController != null) pController.canMove = true;
    }

    // Yeni level'e geçildiğinde sayacı sıfırlamak için
    public void ResetMistakes()
    {
        wrongCount = 0;
        currentFatalMistake = Random.Range(2, 5);
    }
}