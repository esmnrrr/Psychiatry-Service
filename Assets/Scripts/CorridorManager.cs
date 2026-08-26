using UnityEngine;
using TMPro;
using System.Collections; 

public class CorridorManager : MonoBehaviour
{
    [Header("Işınlanma Noktaları (Spawn Points)")]
    [SerializeField] private Transform mainRoomSpawnPoint; // Yeşil kapının içi
    [SerializeField] private Transform signRoomSpawnPoint; // Tabela odasının başı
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
    [SerializeField] private FadeScreen fadeScreen; // kendi fade sistemin (CanvasGroup/Image alpha)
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

    // --- 1. AŞAMA: ANA KORİDORDA KARAR VERME ---

    public void OnMainForwardDoorEntered() 
    {
        if (decisionMadeThisLoop) return;

        if (hasAnomaly) GameManager.Instance.RegisterWrongDecision();
        else GameManager.Instance.RegisterCorrectDecision();

        FinishDecisionPhase();
    }

    public void OnMainBackwardDoorEntered() 
    {
        if (decisionMadeThisLoop) return;

        if (hasAnomaly) GameManager.Instance.RegisterCorrectDecision();
        else GameManager.Instance.RegisterWrongDecision();

        FinishDecisionPhase();
    }

    private void FinishDecisionPhase()
    {
        decisionMadeThisLoop = true;
        UpdateSigns(); // Tabelayı anında güncelle
        
        // Karar verildi, oyuncuyu Tabela Odasına şutla!
        StartCoroutine(TeleportWithFade(signRoomSpawnPoint));
    }

    // --- 2. AŞAMA: TABELA ODASINDAN ÇIKIŞ VE YENİ DÖNGÜ ---
    public void OnSignRoomExitEntered()
    {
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
            decisionMadeThisLoop = false;
            hasAnomaly = anomalyManager.RollForAnomaly();

            if (hasAnomaly) ShowRandomAnomaly();
            else ClearAnomalies();

            StartCoroutine(TeleportWithFade(mainRoomSpawnPoint, () =>
            {
                if (silhouetteManager != null && silhouetteManager.gameObject.activeInHierarchy)
                    silhouetteManager.RepositionBehindPlayer(mainRoomSpawnPoint);
            }));
        }
    }

    // --- IŞINLANMA SİSTEMİ ---

    private IEnumerator TeleportWithFade(Transform targetPoint, System.Action onBlackScreen = null)
    {
        yield return fadeScreen.FadeOut(fadeOutTime); // Ekran kararır

        // Ekran tamamen karardığı an
        CharacterController cc = player.GetComponent<CharacterController>();
        cc.enabled = false;

        player.position = targetPoint.position;
        player.rotation = targetPoint.rotation;
        Physics.SyncTransforms();
        cc.enabled = true;

        onBlackScreen?.Invoke(); // Silüet yaklaştırma gibi işler burada yapılır

        yield return new WaitForSeconds(0.05f); 
        yield return fadeScreen.FadeIn(fadeInTime); // Işık geri gelir
    }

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