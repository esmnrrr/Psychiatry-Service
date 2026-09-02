using UnityEngine;
using TMPro;

public class LoopStateController : MonoBehaviour
{
    [Header("Oyuncu ve Tek Merkez (Start Point)")]
    public Transform player;
    [Tooltip("B koridorundaki Yeşil Çizgi")]
    public Transform startPointAnchor; 

    [Header("Teleport Triggerları")]
    [Tooltip("D koridorundaki mor zar")]
    public TransportTrigger forwardTransportTrigger; 
    [Tooltip("A koridorundaki mor zar")]
    public TransportTrigger backwardTransportTrigger;

    [Header("Karar Durumu")]
    public bool hasAnomaly = false;
    private bool decisionMadeThisLoop = false;

    [Header("Quad Tabelalar")]
    public MeshRenderer[] signRenderers;
    public Texture2D[] signTextures;

    [Header("Etkileşim Odaları")]
    public GameObject[] interactionRooms;
    public Transform[] roomSpawnPoints;

    [Header("Yöneticiler")]
    public AnomalyManager anomalyManager;
    public SilhouetteManager silhouetteManager;
    public Transform silhouetteAnchorPoint;

    private void OnEnable()
    {
        // Gözlemci (Observer) - Turuncu ve Mor çizgileri dinler
        GameEvents.OnStagePrepEntered += HandleStagePrep;
        GameEvents.OnPlayerTeleported += ResetDecisionLock;
    }

    private void OnDisable()
    {
        GameEvents.OnStagePrepEntered -= HandleStagePrep;
        GameEvents.OnPlayerTeleported -= ResetDecisionLock;
    }

    private void Start()
    {
        InitializeLoop();
    }

    private void InitializeLoop()
    {
        if (!GameManager.Instance.isTutorialCompleted)
        {
            hasAnomaly = false;
            anomalyManager.ClearAllAnomalies();
        }
        else
        {
            anomalyManager.ClearAllAnomalies();
            hasAnomaly = anomalyManager.RollForAnomaly();
            if (hasAnomaly) anomalyManager.SelectRandomAnomaly();
        }
        decisionMadeThisLoop = false;
        UpdateSigns();
    }

    // Turuncu Çizgiye (Stage Prep) basıldığında tetiklenir
    private void HandleStagePrep(bool isForward)
    {
        if (decisionMadeThisLoop) return;
        decisionMadeThisLoop = true;

        // 1. Skoru GameManager'a Bildir
        if (isForward)
        {
            if (hasAnomaly) GameManager.Instance.RegisterWrongDecision();
            else GameManager.Instance.RegisterCorrectDecision();
        }
        else // Geri (A'ya doğru) kaçtıysa
        {
            if (hasAnomaly) GameManager.Instance.RegisterCorrectDecision();
            else GameManager.Instance.RegisterWrongDecision();
        }

        // 2. 6 Doğru Karar Kontrolü (Level Sonu)
        if (GameManager.Instance.correctDecisionCount == 6)
        {
            int currentLevelIndex = (int)GameManager.Instance.currentLevel;
            if (currentLevelIndex < interactionRooms.Length)
            {
                interactionRooms[currentLevelIndex].SetActive(true);
                
                // Oyuncu A'dan da gitse, D'den de gitse onu Etkileşim Odasına yönlendir
                forwardTransportTrigger.targetDestination = roomSpawnPoints[currentLevelIndex];
                backwardTransportTrigger.targetDestination = roomSpawnPoints[currentLevelIndex];
                
                player.GetComponent<PlayerController>().ToggleInteractionUI(true);
            }
            anomalyManager.ClearAllAnomalies();
            hasAnomaly = false;
            return; // Etkileşim odasına gidileceği için anomali yükleme işlemlerini atla
        }

        // 6 olmamışsa iki zarın da hedefinin Yeşil Çizgi (Start Point) olduğundan emin ol
        forwardTransportTrigger.targetDestination = startPointAnchor;
        backwardTransportTrigger.targetDestination = startPointAnchor;

        // 3. Sahneyi Hazırla (Anomalileri Değiştir)
        anomalyManager.ClearAllAnomalies();
        hasAnomaly = anomalyManager.RollForAnomaly();
        if (hasAnomaly) anomalyManager.SelectRandomAnomaly();

        // 4. Silüeti Ensene Işınla
        if (silhouetteManager != null && silhouetteManager.gameObject.activeInHierarchy)
        {
            silhouetteManager.RepositionBehindPlayer(silhouetteAnchorPoint);
        }

        // 5. Tabelaları Güncelle
        UpdateSigns();
    }

    private void ResetDecisionLock()
    {
        decisionMadeThisLoop = false;
    }

    // Yeni levele geçildiğinde sistemi ana Start Point'e sıfırlar
    public void TeleportToCorridorStart()
    {
        int previousLevelIndex = (int)GameManager.Instance.currentLevel - 1;
        if (previousLevelIndex >= 0 && previousLevelIndex < interactionRooms.Length)
        {
            interactionRooms[previousLevelIndex].SetActive(false);
        }

        hasAnomaly = false;
        anomalyManager.ClearAllAnomalies();
        player.GetComponent<PlayerController>().ToggleInteractionUI(false);
        decisionMadeThisLoop = false;
        
        // Zarları tekrar Yeşil Çizgiye bağla
        forwardTransportTrigger.targetDestination = startPointAnchor;
        backwardTransportTrigger.targetDestination = startPointAnchor;
        
        UpdateSigns();

        // Oyuncuyu zorla Yeşil Çizgiye oturt
        CharacterController cc = player.GetComponent<CharacterController>();
        cc.enabled = false;
        player.position = startPointAnchor.position;
        player.rotation = startPointAnchor.rotation;
        Physics.SyncTransforms();
        cc.enabled = true;
    }

    private void UpdateSigns()
    {
        if (signRenderers == null || signTextures == null) return;
        int score = GameManager.Instance.correctDecisionCount;
        if (score >= 0 && score < signTextures.Length)
        {
            foreach (var renderer in signRenderers)
            {
                if (renderer != null) renderer.material.mainTexture = signTextures[score];
            }
        }
    }
}