using UnityEngine;
using TMPro;

public class LoopStateController : MonoBehaviour
{
    [Header("Oyuncu ve Tek Merkez (Start Point)")]
    public Transform player;
    public Transform startPointAnchor; 

    [Header("Mor Zar Referansları (Işınlayıcılar)")]
    public TransportTrigger forwardTransportTrigger; 
    public TransportTrigger backwardTransportTrigger;

    [Header("Karar Durumu")]
    public bool hasAnomaly = false;
    private bool decisionMadeThisLoop = false;

    [Header("Etkileşim Odaları")]
    public GameObject[] interactionRooms;
    public Transform[] roomSpawnPoints;

    [Header("Yöneticiler")]
    public AnomalyManager anomalyManager;
    public SilhouetteManager silhouetteManager;
    public Transform silhouetteAnchorPoint;

    private void OnEnable()
    {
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
        if (startPointAnchor == null) Debug.LogError("[LoopStateController] DİKKAT: Start Point Anchor boş! Işınlanma sistemi çökecek. Lütfen Inspector'dan atama yapın.");
        if (forwardTransportTrigger == null || backwardTransportTrigger == null) Debug.LogError("[LoopStateController] DİKKAT: Mor zar referansları eksik!");
        
        InitializeLoop();
    }

    private void InitializeLoop()
    {
        if (!GameManager.Instance.isTutorialCompleted)
        {
            hasAnomaly = false;
            anomalyManager.ClearAllAnomalies();
            Debug.Log("[LoopStateController] Öğretici tur başladı. Anomali yok.");
        }
        else
        {
            anomalyManager.ClearAllAnomalies();
            hasAnomaly = anomalyManager.RollForAnomaly();
            if (hasAnomaly) anomalyManager.SelectRandomAnomaly();
        }
        decisionMadeThisLoop = false;
        GameEvents.OnStageUpdated?.Invoke(GameManager.Instance.correctDecisionCount);
    }

    private void HandleStagePrep(bool isForward)
    {
        if (decisionMadeThisLoop) return;
        decisionMadeThisLoop = true;
        Debug.Log("[LoopStateController] Sarı Çizgiden sinyal alındı. Karar işleniyor...");

        if (isForward)
        {
            if (hasAnomaly) GameManager.Instance.RegisterWrongDecision();
            else GameManager.Instance.RegisterCorrectDecision();
        }
        else 
        {
            if (hasAnomaly) GameManager.Instance.RegisterCorrectDecision();
            else GameManager.Instance.RegisterWrongDecision();
        }

        // currentStage değişkeni senin LoopStateController'ında evreyi tutan sayacın adıdır.
        GameEvents.OnStageUpdated?.Invoke(GameManager.Instance.correctDecisionCount);

        if (GameManager.Instance.correctDecisionCount == 6)
        {
            Debug.Log("<color=green>[LoopStateController] 6 DOĞRU KARAR! Işınlayıcıların hedefi Etkileşim Odasına çevriliyor.</color>");
            int currentLevelIndex = (int)GameManager.Instance.currentLevel;
            if (currentLevelIndex < interactionRooms.Length)
            {
                interactionRooms[currentLevelIndex].SetActive(true);
                if(forwardTransportTrigger != null) forwardTransportTrigger.targetDestination = roomSpawnPoints[currentLevelIndex];
                if(backwardTransportTrigger != null) backwardTransportTrigger.targetDestination = roomSpawnPoints[currentLevelIndex];
                //player.GetComponent<PlayerController>().ToggleInteractionUI(true);
            }
            anomalyManager.ClearAllAnomalies();
            hasAnomaly = false;
            return; 
        }

        // Zarların hedefini ana merkeze bağla (Eğer Inspector'da atandıysa)
        if (startPointAnchor != null)
        {
            if(forwardTransportTrigger != null) forwardTransportTrigger.targetDestination = startPointAnchor;
            if(backwardTransportTrigger != null) backwardTransportTrigger.targetDestination = startPointAnchor;
        }

        anomalyManager.ClearAllAnomalies();
        hasAnomaly = anomalyManager.RollForAnomaly();
        if (hasAnomaly) anomalyManager.SelectRandomAnomaly();

        if (silhouetteManager != null && silhouetteManager.gameObject.activeInHierarchy)
        {
            silhouetteManager.RepositionBehindPlayer(silhouetteAnchorPoint);
        }
    }

    private void ResetDecisionLock()
    {
        decisionMadeThisLoop = false;
    }

    public void TeleportToCorridorStart()
    {
        int prevIdx = (int)GameManager.Instance.currentLevel - 1;
        if (prevIdx >= 0 && prevIdx < interactionRooms.Length) interactionRooms[prevIdx].SetActive(false);

        hasAnomaly = false;
        anomalyManager.ClearAllAnomalies();
        //player.GetComponent<PlayerController>().ToggleInteractionUI(false);
        decisionMadeThisLoop = false;
        
        if (startPointAnchor != null)
        {
            if(forwardTransportTrigger != null) forwardTransportTrigger.targetDestination = startPointAnchor;
            if(backwardTransportTrigger != null) backwardTransportTrigger.targetDestination = startPointAnchor;
        }
        
        GameEvents.OnStageUpdated?.Invoke(GameManager.Instance.correctDecisionCount);

        CharacterController cc = player.GetComponent<CharacterController>();
        cc.enabled = false;
        player.position = startPointAnchor.position;
        player.rotation = startPointAnchor.rotation;
        Physics.SyncTransforms();
        cc.enabled = true;
    }
}