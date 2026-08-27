using UnityEngine;
using TMPro;
using System.Collections; 

public class CorridorManager : MonoBehaviour
{
    [Header("Işınlanma Noktaları (Spawn Points)")]
    [SerializeField] private Transform mainRoomSpawnPoint; // Koridorun başı
    [SerializeField] private Transform player;

    [Header("Karar Durumu")]
    public bool hasAnomaly = false;
    private bool decisionMadeThisLoop = false; 

    [Header("Tabelalar (UI)")]
    [SerializeField] private TMP_Text[] scoreSigns; 

    [Header("Etkileşim Odaları Işınlanma Noktaları")]
    [SerializeField] private Transform[] roomSpawnPoints; 
    [SerializeField] private GameObject[] interactionRooms; 

    [Header("Yöneticiler")]
    public AnomalyManager anomalyManager; 
    public SilhouetteManager silhouetteManager; 

    [Header("Anomali Objeleri")]
    [SerializeField] private GameObject[] anomalyObjects;

    [Header("Fade Ayarları")]
    [SerializeField] private FadeScreen fadeScreen; 
    [SerializeField] private float fadeOutTime = 0.3f;
    [SerializeField] private float fadeInTime = 0.3f;

    private void Start()
    {
        // 1. ÖĞRETİCİ TUR KONTROLÜ
        if (!GameManager.Instance.isTutorialCompleted)
        {
            hasAnomaly = false;
            ClearAnomalies();
            Debug.Log("Oyun öğretici turda başladı. Anomali yok.");
        }
        else
        {
            hasAnomaly = anomalyManager.RollForAnomaly();
            if (hasAnomaly) ShowRandomAnomaly();
            else ClearAnomalies();
        }
        
        decisionMadeThisLoop = false; 
        UpdateSigns(); 
    }

    // =========================================================
    // 1. AŞAMA: KAPI A (KARAR KAYDEDİLİR VE IŞINLANMA BAŞLATILIR)
    // =========================================================

    public void OnDoorA_ForwardEntered() 
    {
        if (decisionMadeThisLoop) return;

        if (hasAnomaly) GameManager.Instance.RegisterWrongDecision();
        else GameManager.Instance.RegisterCorrectDecision();

        decisionMadeThisLoop = true;
        
        // YENİ EKLENEN SATIR: Karar verildikten sonra ışınlanma sistemini tetikle!
        OnDoorB_Entered(); 
    }

    public void OnDoorA_BackwardEntered() 
    {
        if (decisionMadeThisLoop) return;

        if (hasAnomaly) GameManager.Instance.RegisterCorrectDecision();
        else GameManager.Instance.RegisterWrongDecision();

        decisionMadeThisLoop = true;
        
        // YENİ EKLENEN SATIR: Karar verildikten sonra ışınlanma sistemini tetikle!
        OnDoorB_Entered(); 
    }

    // =========================================================
    // 2. AŞAMA: KAPI B (SİYAH EKRAN VE ASIL IŞINLANMA BURADA)
    // =========================================================
    
    public void OnDoorB_Entered()
    {
        // GDD Kuralı: Sayaç 6 olduysa bir sonraki evrenin etkileşim odasına yolla
        if (GameManager.Instance.correctDecisionCount == 6)
        {
            int currentLevelIndex = (int)GameManager.Instance.currentLevel;
            interactionRooms[currentLevelIndex].SetActive(true);

            StartCoroutine(TeleportWithFade(roomSpawnPoints[currentLevelIndex], () =>
            {
                player.GetComponent<PlayerController>().ToggleInteractionUI(true);
                ClearAnomalies();
            }));
        }
        else
        {
            // 6 olmadıysa yeni anomali zarı at ve oyuncuyu koridorun başına at
            decisionMadeThisLoop = false;
            hasAnomaly = anomalyManager.RollForAnomaly();

            if (hasAnomaly) ShowRandomAnomaly();
            else ClearAnomalies();
            
            UpdateSigns(); // Skoru güncelle

            StartCoroutine(TeleportWithFade(mainRoomSpawnPoint, () =>
            {
                // GDD Kuralı: Silüet oyuncunun arkasında belirir
                if (silhouetteManager != null && silhouetteManager.gameObject.activeInHierarchy)
                    silhouetteManager.RepositionBehindPlayer(mainRoomSpawnPoint);
            }));
        }
    }

    // --- IŞINLANMA SİSTEMİ ---

    private IEnumerator TeleportWithFade(Transform targetPoint, System.Action onBlackScreen = null)
    {
        yield return fadeScreen.FadeOut(fadeOutTime); // Ekran kararır

        CharacterController cc = player.GetComponent<CharacterController>();
        cc.enabled = false;

        player.position = targetPoint.position;
        player.rotation = targetPoint.rotation;
        Physics.SyncTransforms();
        cc.enabled = true;

        onBlackScreen?.Invoke(); 

        yield return new WaitForSeconds(0.05f); 
        yield return fadeScreen.FadeIn(fadeInTime); // Işık geri gelir
    }

    // Yeni bölüm başlarken çağrılır
    public void TeleportToCorridorStart() 
    {
        int previousLevelIndex = (int)GameManager.Instance.currentLevel - 1;
        if(previousLevelIndex >= 0 && previousLevelIndex < interactionRooms.Length)
        {
            interactionRooms[previousLevelIndex].SetActive(false);
        }
        
        hasAnomaly = false;
        player.GetComponent<PlayerController>().ToggleInteractionUI(false);
        
        decisionMadeThisLoop = false; 

        StartCoroutine(TeleportWithFade(mainRoomSpawnPoint));
    }

    // --- YARDIMCI FONKSİYONLAR ---
    
    private void UpdateSigns()
    {
        if (scoreSigns == null) return;
        foreach (var sign in scoreSigns)
        {
            if (sign != null) sign.text = GameManager.Instance.correctDecisionCount.ToString();
        }
    }

    private void ShowRandomAnomaly()
    {
        ClearAnomalies();
        if (anomalyObjects.Length == 0) return; 
        int randomIndex = Random.Range(0, anomalyObjects.Length);
        anomalyObjects[randomIndex].SetActive(true);
    }

    private void ClearAnomalies()
    {
        foreach (GameObject obj in anomalyObjects)
        {
            obj.SetActive(false);
        }
    }
}