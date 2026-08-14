using UnityEngine;
using TMPro;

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
            // Eğer oyuncu 2. evreden (kayıttan) devam ediyorsa direkt zar atabilir
            hasAnomaly = anomalyManager.RollForAnomaly();
            if (hasAnomaly) ShowRandomAnomaly();
            else ClearAnomalies();
        }
        
        decisionMadeThisLoop = false; 
        UpdateSigns(); 
    }

    // --- 1. AŞAMA: ANA KORİDORDA KARAR VERME ---

    public void OnMainForwardDoorEntered() // Mor Kapıya (İleri) Girdi
    {
        if (decisionMadeThisLoop) return;

        if (hasAnomaly) GameManager.Instance.RegisterWrongDecision();
        else GameManager.Instance.RegisterCorrectDecision();

        FinishDecisionPhase();
    }

    public void OnMainBackwardDoorEntered() // Yeşil Kapıya (Geri) Döndü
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
        TeleportTo(signRoomSpawnPoint);
    }

    // --- 2. AŞAMA: TABELA ODASINDAN ÇIKIŞ VE YENİ DÖNGÜ ---

    public void OnSignRoomExitEntered()
    {
        // Sayaç 6 olduysa etkileşim odasına yolla
        if (GameManager.Instance.correctDecisionCount == 6)
        {
            int currentLevelIndex = (int)GameManager.Instance.currentLevel;
            interactionRooms[currentLevelIndex].SetActive(true);
            
            TeleportTo(roomSpawnPoints[currentLevelIndex]);
            player.GetComponent<PlayerController>().ToggleInteractionUI(true);
            ClearAnomalies();
        }
        else
        {
            // Sayaç 6 değilse yeni döngüyü hazırla ve Ana Koridora yolla
            decisionMadeThisLoop = false;
            hasAnomaly = anomalyManager.RollForAnomaly();

            if (hasAnomaly) ShowRandomAnomaly();
            else ClearAnomalies();

            if (silhouetteManager != null && silhouetteManager.gameObject.activeInHierarchy)
            {
                silhouetteManager.RepositionBehindPlayer(mainRoomSpawnPoint);
            }

            TeleportTo(mainRoomSpawnPoint);
        }
    }

    // --- BASİT VE KUSURSUZ IŞINLANMA FONKSİYONU ---
    private void TeleportTo(Transform targetPoint)
    {
        CharacterController cc = player.GetComponent<CharacterController>();
        cc.enabled = false;
        
        player.position = targetPoint.position;
        player.rotation = targetPoint.rotation;
        
        Physics.SyncTransforms(); // Düşmeyi engelleyen güvenlik kodu
        cc.enabled = true;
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

    public void TeleportToCorridorStart() // GameManager bölüm atladığında çağırır
    {
        int previousLevelIndex = (int)GameManager.Instance.currentLevel - 1;
        if(previousLevelIndex >= 0 && previousLevelIndex < interactionRooms.Length)
        {
            interactionRooms[previousLevelIndex].SetActive(false);
        }
        
        hasAnomaly = false;
        player.GetComponent<PlayerController>().ToggleInteractionUI(false);
        
        decisionMadeThisLoop = false; // Yeni evreye geçtik, kapıların kilidini tekrar aç!

        // Yeni bölüm başlarken karakteri sıfırdan Ana Koridora at
        TeleportTo(mainRoomSpawnPoint);
    }
}