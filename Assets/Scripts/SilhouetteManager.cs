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
        // OBSERVER PATTERN: GameManager'daki 'Yanlış Karar' sinyaline abone oluyoruz
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnWrongDecision += HandleWrongDecision;
        }

        // Oyun başlar başlamaz dumanı manuel olarak ateşle!
        ParticleSystem[] particles = GetComponentsInChildren<ParticleSystem>();
        foreach(ParticleSystem p in particles)
        {
            p.Play(true);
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
        // 1. DOĞRU MATEMATİK
        float currentDistance = baseDistance - (wrongCount * approachStep); 
        currentDistance = Mathf.Max(currentDistance, 2f);

        // 2. Yönü yere paralel hale getir
        Vector3 flatForward = startPoint.forward;
        flatForward.y = 0; 
        flatForward.Normalize();
        
        // KAYBOLAN SATIRLAR GERİ GELDİ: spawnPos'u burada tanımlayıp hesaplıyoruz!
        Vector3 spawnPos = startPoint.position + (flatForward * currentDistance);
        spawnPos.y = startPoint.position.y; 

        // 3. Pozisyonu uygula
        transform.position = spawnPos;

        // 4. Silüet her zaman oyuncuya (sana) baksın
        Vector3 lookPos = player.position;
        lookPos.y = transform.position.y; 
        transform.LookAt(lookPos);

        // 5. TÜM DUMANLARI ZORLA SIFIRLA VE BAŞLAT
        ParticleSystem[] particles = GetComponentsInChildren<ParticleSystem>();
        foreach(ParticleSystem p in particles)
        {
            // Önce dumanı tamamen durdur ve hafızadaki ışınlanma izlerini yok et
            p.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            
            // Canan yeni yerine oturduktan sonra dumanı tertemiz başlat
            p.Play(true);
        }

        // 6. Eğer hata sayısı eşik değerine ulaştıysa jump scare başlat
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
        
        // Yürüme/etkileşim kilidini aç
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