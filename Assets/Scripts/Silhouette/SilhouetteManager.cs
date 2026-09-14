using UnityEngine;
using System.Collections;

[RequireComponent(typeof(SilhouetteJumpscare))]
public class SilhouetteManager : MonoBehaviour
{
    [Header("Konumlandırma")]
    public Transform player;
    public float baseDistance = 15f; 
    public float approachStep = 4f;  

    private int wrongCount = 0;
    private int currentFatalMistake; 
    
    private SilhouetteJumpscare jumpscareTrigger;
    private bool isAmbushPending = false; 

    private void Awake()
    {
        jumpscareTrigger = GetComponent<SilhouetteJumpscare>();
    }

    private void Start()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.OnWrongDecision += HandleWrongDecision;

        GameEvents.OnPlayerTeleported += HandlePlayerTeleported;

        ResetMistakes();
        PlayAllParticles();
    }

    private void PlayAllParticles()
    {
        ParticleSystem[] particles = GetComponentsInChildren<ParticleSystem>();
        foreach(ParticleSystem p in particles) p.Play(true);
    }

    private void OnDestroy()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.OnWrongDecision -= HandleWrongDecision;
        
        GameEvents.OnPlayerTeleported -= HandlePlayerTeleported;
    }

    private void HandleWrongDecision()
    {
        wrongCount++;
        Debug.Log($"[Silüet] Hata: {wrongCount}/{currentFatalMistake}");

        if (wrongCount >= currentFatalMistake)
        {
            isAmbushPending = true;
        }
    }

    // LoopStateController bunu her sarı çizgide çağırır
    public void RepositionBehindPlayer(Transform startPoint)
    {
        // DİKKAT: "if (isAmbushPending) return;" satırını tamamen SİLDİK!
        // Pusu atacak olsa bile silueti koridordaki yerine (startPoint'e göre) koysun.

        float currentDistance = Mathf.Max(baseDistance - (wrongCount * approachStep), 2f);
        
        // OYUNCUNUN DEĞİL, KORİDORUN YÖNÜ: Bu sayede nereye bakarsan bak siluet her zaman koridorun ortasında doğar.
        Vector3 flatForward = startPoint.forward;
        flatForward.y = 0; 
        flatForward.Normalize();
        
        Vector3 spawnPos = startPoint.position + (flatForward * currentDistance);
        spawnPos.y = startPoint.position.y; 
        transform.position = spawnPos;

        // Siluet, oyuncu daha ışınlanmadan Start Point'e doğru dönüp pusuda beklemeye başlar
        Vector3 lookPos = startPoint.position;
        lookPos.y = transform.position.y; 
        transform.LookAt(lookPos);

        ResetAndPlayParticles();
    }

    private void HandlePlayerTeleported()
    {
        if (isAmbushPending)
        {
            StartCoroutine(AmbushRoutine());
        }
    }

    private IEnumerator AmbushRoutine()
    {
        // 1. OYUNCU IŞINLANDIĞI AN YERİNİ KAYDET
        yield return new WaitForSeconds(0.1f);
        Vector3 teleportLandPos = player.position;

        // 2. OYUNCU KAPIYI AÇIP 4 METRE YÜRÜYENE KADAR BEKLE
        while (Vector3.Distance(player.position, teleportLandPos) < 4.0f)
        {
            // Sen odanın içindeyken o sadece kafasıyla seni takip eder (Idle animasyonunda bekler)
            transform.LookAt(new Vector3(player.position.x, transform.position.y, player.position.z));
            yield return null; 
        }

        // 3. OYUNCU ODADAN ÇIKTI! SALDIRI EMRİNİ VER.
        jumpscareTrigger.ExecuteScare(player);

        isAmbushPending = false;
        ResetMistakes();
    }

    private void ResetMistakes()
    {
        wrongCount = 0;
        currentFatalMistake = Random.Range(2, 5); 
        Debug.Log($"<color=orange>[Silüet] Sistem Sıfırlandı. Yeni Hata Limiti Zarı Atıldı: {currentFatalMistake}</color>");
    }

    private void ResetAndPlayParticles()
    {
        ParticleSystem[] particles = GetComponentsInChildren<ParticleSystem>();
        foreach(ParticleSystem p in particles)
        {
            p.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            p.Play(true);
        }
    }
}