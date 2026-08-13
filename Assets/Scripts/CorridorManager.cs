using UnityEngine;

public class CorridorManager : MonoBehaviour
{
    [Header("Karakterin Işınlanacağı Hedef Noktalar")]
    [SerializeField] private Transform spawnPoint1; // Yeşil bölgenin başlangıcındaki güvenli doğma noktası
    [SerializeField] private Transform spawnPoint2; // Kırmızı bölgenin başlangıcındaki güvenli doğma noktası
    [SerializeField] private Transform startPoint;  // Oyun ilk başladığında veya sıfırlandığında doğacağı nokta
    [SerializeField] private Transform player;

    [Header("Karar ve Döngü Durumu")]
    public bool hasAnomaly = false;
    private bool decisionMadeThisLoop = false; 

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
        UpdateSigns(); 
    }

    // --- KARAR NOKTALARI (SAYAÇLAR) ---

    public void OnSayac2Entered() // İLERİ YÖN
    {
        if (decisionMadeThisLoop) return; 

        if (hasAnomaly) GameManager.Instance.RegisterWrongDecision(); 
        else GameManager.Instance.RegisterCorrectDecision(); 

        decisionMadeThisLoop = true; 
        UpdateSigns();
    }

    public void OnSayac1Entered() // GERİ YÖN
    {
        if (decisionMadeThisLoop) return; 

        if (hasAnomaly) GameManager.Instance.RegisterCorrectDecision(); 
        else GameManager.Instance.RegisterWrongDecision(); 

        decisionMadeThisLoop = true;
        UpdateSigns();
    }

    // --- IŞINLANMA NOKTALARI (TRIGGERS) ---

    public void OnTrigger2Entered()
    {
        // Kırmızı kapıdan çıkınca, yeşil bölgenin başına (spawnPoint1) ışınlan
        TeleportPlayerBasic(spawnPoint1);
    }

    public void OnTrigger1Entered()
    {
        // Yeşil kapıdan çıkınca, kırmızı bölgenin başına (spawnPoint2) ışınlan
        TeleportPlayerBasic(spawnPoint2);
    }

    // İLK ATTIĞIN, TERTEMİZ ÇALIŞAN IŞINLANMA MANTIĞI
    private void TeleportPlayerBasic(Transform targetSpawnPoint)
    {
        CharacterController cc = player.GetComponent<CharacterController>();
        cc.enabled = false;
        
        try
        {
            if (GameManager.Instance.correctDecisionCount == 6)
            {
                int currentLevelIndex = (int)GameManager.Instance.currentLevel;
                interactionRooms[currentLevelIndex].SetActive(true);
                player.position = roomSpawnPoints[currentLevelIndex].position;
                player.GetComponent<PlayerController>().ToggleInteractionUI(true);
                
                ClearAnomalies();
            }
            else
            {
                // Dümdüz, hatasız, eski usül ışınlanma:
                player.position = targetSpawnPoint.position;
                player.rotation = targetSpawnPoint.rotation;

                // YENİ DÖNGÜ
                decisionMadeThisLoop = false; 
                hasAnomaly = anomalyManager.RollForAnomaly(); 

                if (hasAnomaly) ShowRandomAnomaly();
                else ClearAnomalies();
            }

            if (silhouetteManager != null && silhouetteManager.gameObject.activeInHierarchy)
            {
                silhouetteManager.RepositionBehindPlayer(targetSpawnPoint); 
            }
        }
        finally
        {
            cc.enabled = true;
        }
    }

    private void UpdateSigns()
    {
        Debug.Log("==================================");
        Debug.Log("🪧 [TABELA] MEVCUT SAYAÇ: " + GameManager.Instance.correctDecisionCount + " / 6");
        Debug.Log("==================================");
    }

    private void ShowRandomAnomaly()
    {
        ClearAnomalies();
        if (anomalyObjects.Length == 0) return; 

        int randomIndex = Random.Range(0, anomalyObjects.Length);
        anomalyObjects[randomIndex].SetActive(true);
        Debug.Log("👁️ Görsel Anomali Aktif Edildi: " + anomalyObjects[randomIndex].name);
    }

    private void ClearAnomalies()
    {
        foreach (GameObject obj in anomalyObjects)
        {
            obj.SetActive(false);
        }
    }

    public void TeleportToCorridorStart()
    {
        CharacterController cc = player.GetComponent<CharacterController>();
        cc.enabled = false;
        
        int previousLevelIndex = (int)GameManager.Instance.currentLevel - 1;
        if(previousLevelIndex >= 0 && previousLevelIndex < interactionRooms.Length)
        {
            interactionRooms[previousLevelIndex].SetActive(false);
        }
        
        player.position = startPoint.position;
        hasAnomaly = false; 
        
        player.GetComponent<PlayerController>().ToggleInteractionUI(false);
        cc.enabled = true;
    }
}