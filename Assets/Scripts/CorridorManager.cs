using UnityEngine;
using TMPro;
using System.Collections; 

public class CorridorManager : MonoBehaviour
{
    [Header("Işınlanma Noktaları (Spawn Points)")]
    [SerializeField] private Transform mainRoomSpawnPoint; 
    [SerializeField] private Transform player;

    [Header("Karar Durumu")]
    public bool hasAnomaly = false;
    private bool decisionMadeThisLoop = false; 

    [Header("Quad Tabelalar")]
    [SerializeField] private MeshRenderer[] signRenderers; 
    [SerializeField] private Texture2D[] signTextures; 

    [Header("Etkileşim Odaları Işınlanma Noktaları")]
    [SerializeField] private Transform[] roomSpawnPoints; 
    [SerializeField] private GameObject[] interactionRooms; 

    [Header("Yöneticiler")]
    public AnomalyManager anomalyManager; 
    public SilhouetteManager silhouetteManager; 

    [Header("Silüet Ayarları")]
    [SerializeField] private Transform silhouetteAnchorPoint; 

    private void Start()
    {
        if (!GameManager.Instance.isTutorialCompleted)
        {
            hasAnomaly = false;
            anomalyManager.ClearAllAnomalies(); 
            Debug.Log("Oyun öğretici turda başladı. Anomali yok.");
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

    public void OnDoorA_ForwardEntered(Transform sourceTrigger) 
    {
        if (decisionMadeThisLoop) return;

        if (hasAnomaly) GameManager.Instance.RegisterWrongDecision();
        else GameManager.Instance.RegisterCorrectDecision();

        decisionMadeThisLoop = true;
        OnDoorB_Entered(sourceTrigger, mainRoomSpawnPoint); // İleri gidildiğinde A'ya döner
    }

    public void OnDoorA_BackwardEntered(Transform sourceTrigger) 
    {
        if (decisionMadeThisLoop) return;

        if (hasAnomaly) GameManager.Instance.RegisterCorrectDecision();
        else GameManager.Instance.RegisterWrongDecision();

        decisionMadeThisLoop = true;
        OnDoorB_Entered(sourceTrigger, mainRoomSpawnPoint); // Geri dönüldüğünde E'ye döner
    }

    public void OnDoorB_Entered(Transform sourceTrigger, Transform targetSpawnPoint) // Hedef parametresi eklendi
    {
        if (GameManager.Instance.correctDecisionCount == 6)
        {
            int currentLevelIndex = (int)GameManager.Instance.currentLevel;
            interactionRooms[currentLevelIndex].SetActive(true);

            StartCoroutine(TeleportPlayer(sourceTrigger, roomSpawnPoints[currentLevelIndex], () =>
            {
                player.GetComponent<PlayerController>().ToggleInteractionUI(true);
                anomalyManager.ClearAllAnomalies();
            }));
        }
        else
        {
            decisionMadeThisLoop = false;
            anomalyManager.ClearAllAnomalies();
            
            hasAnomaly = anomalyManager.RollForAnomaly();
            if (hasAnomaly) anomalyManager.SelectRandomAnomaly();
            
            UpdateSigns(); 

            StartCoroutine(TeleportPlayer(sourceTrigger, targetSpawnPoint, () => // Artık dinamik hedefe gidiyor
            {
                if (silhouetteManager != null && silhouetteManager.gameObject.activeInHierarchy)
                {
                    silhouetteManager.RepositionBehindPlayer(silhouetteAnchorPoint);
                }
            }));
        }
    }

    private IEnumerator TeleportPlayer(Transform sourcePoint, Transform targetPoint, System.Action onTeleport = null)
    {
        CharacterController cc = player.GetComponent<CharacterController>();
        cc.enabled = false;

        if (sourcePoint != null)
        {
            Vector3 relativePosition = sourcePoint.InverseTransformPoint(player.position);
            player.position = targetPoint.TransformPoint(relativePosition);

            Quaternion relativeRotation = Quaternion.Inverse(sourcePoint.rotation) * player.rotation;
            player.rotation = targetPoint.rotation * relativeRotation;
        }
        else
        {
            player.position = targetPoint.position;
            player.rotation = targetPoint.rotation;
        }

        Physics.SyncTransforms();
        cc.enabled = true;
        yield return null; 
        
        onTeleport?.Invoke(); 
    }

    public void TeleportToCorridorStart() 
    {
        int previousLevelIndex = (int)GameManager.Instance.currentLevel - 1;
        if(previousLevelIndex >= 0 && previousLevelIndex < interactionRooms.Length)
        {
            interactionRooms[previousLevelIndex].SetActive(false);
        }
        
        hasAnomaly = false;
        anomalyManager.ClearAllAnomalies();
        
        player.GetComponent<PlayerController>().ToggleInteractionUI(false);
        decisionMadeThisLoop = false; 

        StartCoroutine(TeleportPlayer(null, mainRoomSpawnPoint));
    }

    private void UpdateSigns()
    {
        if (signRenderers == null || signTextures == null) return;

        int score = GameManager.Instance.correctDecisionCount;
        if (score >= 0 && score < signTextures.Length)
        {
            foreach (var renderer in signRenderers)
            {
                if (renderer != null)
                {
                    renderer.material.mainTexture = signTextures[score];
                }
            }
        }
    }
}