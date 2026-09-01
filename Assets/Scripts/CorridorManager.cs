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

    [Header("Tabelalar (UI)")]
    [SerializeField] private TMP_Text[] scoreSigns; 

    [Header("Etkileşim Odaları Işınlanma Noktaları")]
    [SerializeField] private Transform[] roomSpawnPoints; 
    [SerializeField] private GameObject[] interactionRooms; 

    [Header("Yöneticiler")]
    public AnomalyManager anomalyManager; 
    public SilhouetteManager silhouetteManager; 

    [Header("Silüet Ayarları")]
    [SerializeField] private Transform silhouetteAnchorPoint; 

    [Header("UI Yöneticileri")]
    public FadeScreen fadeScreen;

    private void Start()
    {
        // 1. ÖĞRETİCİ TUR KONTROLÜ
        if (!GameManager.Instance.isTutorialCompleted)
        {
            hasAnomaly = false;
            anomalyManager.ClearAllAnomalies(); // Temizlik işi artık AnomalyManager'da!
            Debug.Log("Oyun öğretici turda başladı. Anomali yok.");
        }
        else
        {
            anomalyManager.ClearAllAnomalies();
            hasAnomaly = anomalyManager.RollForAnomaly(); // Zarı at
            
            if (hasAnomaly) anomalyManager.SelectRandomAnomaly(); // Zar anomali derse seç
        }
        
        decisionMadeThisLoop = false; 
        UpdateSigns(); 
    }

    public void OnDoorA_ForwardEntered() 
    {
        if (decisionMadeThisLoop) return;

        if (hasAnomaly) GameManager.Instance.RegisterWrongDecision();
        else GameManager.Instance.RegisterCorrectDecision();

        decisionMadeThisLoop = true;
        OnDoorB_Entered(); 
    }

    public void OnDoorA_BackwardEntered() 
    {
        if (decisionMadeThisLoop) return;

        if (hasAnomaly) GameManager.Instance.RegisterCorrectDecision();
        else GameManager.Instance.RegisterWrongDecision();

        decisionMadeThisLoop = true;
        OnDoorB_Entered(); 
    }

    public void OnDoorB_Entered()
    {
        if (GameManager.Instance.correctDecisionCount == 6)
        {
            int currentLevelIndex = (int)GameManager.Instance.currentLevel;
            interactionRooms[currentLevelIndex].SetActive(true);

            StartCoroutine(TeleportWithFade(roomSpawnPoints[currentLevelIndex], () =>
            {
                player.GetComponent<PlayerController>().ToggleInteractionUI(true);
                anomalyManager.ClearAllAnomalies();
            }));
        }
        else
        {
            decisionMadeThisLoop = false;
            anomalyManager.ClearAllAnomalies();
            
            // YENİ SİSTEM: Tüm anomali kararları tek bir merkezden verilir
            hasAnomaly = anomalyManager.RollForAnomaly();
            if (hasAnomaly) anomalyManager.SelectRandomAnomaly();
            
            UpdateSigns(); 

            StartCoroutine(TeleportWithFade(mainRoomSpawnPoint, () =>
            {
                if (silhouetteManager != null && silhouetteManager.gameObject.activeInHierarchy)
                {
                    silhouetteManager.RepositionBehindPlayer(silhouetteAnchorPoint);
                }
            }));
        }
    }

    private IEnumerator TeleportWithFade(Transform targetPoint, System.Action onTeleport = null)
    {
        CharacterController cc = player.GetComponent<CharacterController>();
        
        // 1. Motoru kapat
        cc.enabled = false;

        // 2. Yeni yere taşı ve pozisyonu Unity'ye zorla işlet
        player.position = targetPoint.position;
        player.rotation = targetPoint.rotation;
        Physics.SyncTransforms();

        // 3. HATA ÇÖZÜMÜ: Motoru 1 kare beklemeden HEMEN aç
        cc.enabled = true;

        // 4. Şimdi 1 kare bekle ki her şey yerine otursun
        yield return null; 
        
        onTeleport?.Invoke(); 
    }

    // private IEnumerator TeleportWithFade(Transform targetPoint, System.Action onTeleport = null)
    // {
    //     // 1. Işınlanmadan ÖNCE ekranı karart (0.5 saniyede kararır, kod bitene kadar bekler)
    //     if (fadeScreen != null) 
    //     {
    //         yield return StartCoroutine(fadeScreen.FadeOut(0.5f));
    //     }

    //     CharacterController cc = player.GetComponent<CharacterController>();
        
    //     // 2. Motoru kapat
    //     cc.enabled = false;

    //     // 3. Yeni yere taşı ve pozisyonu Unity'ye zorla işlet
    //     player.position = targetPoint.position;
    //     player.rotation = targetPoint.rotation;
    //     Physics.SyncTransforms();

    //     // 4. HATA ÇÖZÜMÜ: Motoru 1 kare beklemeden HEMEN aç
    //     cc.enabled = true;

    //     // 5. Şimdi 1 kare bekle ki her şey yerine otursun
    //     yield return null; 
        
    //     onTeleport?.Invoke(); 

    //     // 6. Işınlanma BİTTİKTEN SONRA ekranı aydınlat (0.5 saniyede geri açılır)
    //     if (fadeScreen != null) 
    //     {
    //         yield return StartCoroutine(fadeScreen.FadeIn(0.5f));
    //     }
    // }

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

        StartCoroutine(TeleportWithFade(mainRoomSpawnPoint));
    }

    private void UpdateSigns()
    {
        if (scoreSigns == null) return;
        foreach (var sign in scoreSigns)
        {
            if (sign != null) sign.text = GameManager.Instance.correctDecisionCount.ToString();
        }
    }
}