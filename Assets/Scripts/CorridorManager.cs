using UnityEngine;

public class CorridorManager : MonoBehaviour
{
    [Header("Işınlanma Noktası")]
    [SerializeField] private Transform startPoint; // Koridorun Başlangıcı 
    [SerializeField] private Transform endPoint;   // Koridorun Sonu 
    [SerializeField] private Transform player;    

    [Header("Tetikleyici Referansları")]
    [SerializeField] private Transform forwardTriggerTransform;
    [SerializeField] private Transform backwardTriggerTransform; 

    [Header("Anomali Durumu (Test İçin)")]
    public bool hasAnomaly = false; 

    [Header("Etkileşim Odaları Işınlanma Noktaları")]
    [Tooltip("Sırasıyla: 0-İnkar, 1-Öfke, 2-Pazarlık, 3-Depresyon, 4-Kabullenme, 5-Gerçeklik")]
    [SerializeField] private Transform[] roomSpawnPoints; // Array haline getirdik
    [SerializeField] private GameObject[] interactionRooms; // Sahnede SetActive=false olarak bekleyen odaların listesi

    [Header("Yöneticiler")]
    public AnomalyManager anomalyManager; // Zarı atacak yönetici
    public SilhouetteManager silhouetteManager; // Silüet için yönetici

    [Header("Anomali Objeleri (Test İçin)")]
    // Sahnedeki kırmızı küpleri tutacağımız liste
    [SerializeField] private GameObject[] anomalyObjects;

    // İleri gidiş kapısından geçildiğinde tetiklenir
    public void OnForwardTriggerEntered()
    {
        if (hasAnomaly)
        {
            // Anomali varken ilerlemek YANLIŞ karardır
            GameManager.Instance.RegisterWrongDecision();
        }
        else
        {
            // Anomali yokken ilerlemek DOĞRU karardır
            GameManager.Instance.RegisterCorrectDecision();
        }
        // İleri giderken startPoint de doğ
        TeleportPlayerSeamless(forwardTriggerTransform, startPoint);
    }

    // Geri dönüş kapısından geçildiğinde tetiklenir
    public void OnBackwardTriggerEntered()
    {
        if (hasAnomaly)
        {
            // Anomali varken geri dönmek DOĞRU karardır
            GameManager.Instance.RegisterCorrectDecision();
        }
        else
        {
            // Anomali yokken geri dönmek YANLIŞ karardır
            GameManager.Instance.RegisterWrongDecision();
        }
        // Geri dönerken endPoint de doğmalı ki tersten koridora girsin
        // Eğer endPoint yoksa yine startPoint kullanılabilir
        Transform targetDestination = (endPoint != null) ? endPoint : startPoint;
        TeleportPlayerSeamless(backwardTriggerTransform, targetDestination);
    }

    private void TeleportPlayerSeamless(Transform sourceTrigger, Transform targetPoint)
    {
        CharacterController cc = player.GetComponent<CharacterController>();
        cc.enabled = false;
        
        try{
            // EĞER SAYAÇ 6 OLDUYSA MEVCUT EVRENİN ODASINA IŞINLA
            if (GameManager.Instance.correctDecisionCount == 6)
            {
                // GameManager'daki enum'u (Denial=0, Anger=1 vs.) sayıya çeviriyoruz
                int currentLevelIndex = (int)GameManager.Instance.currentLevel;
                
                // İlgili etkileşim odasını aktif ediyoruz
                interactionRooms[currentLevelIndex].SetActive(true);

                // O sayıdaki odaya ışınlıyoruz
                player.position = roomSpawnPoints[currentLevelIndex].position;
                
                // Odaya girildiğinde Crosshair UI'ını açıyoruz!
                player.GetComponent<PlayerController>().ToggleInteractionUI(true);
                
                Debug.Log("6 Doğru Karar! Oyuncu " + GameManager.Instance.currentLevel + " odasına ışınlandı.");
                // Etkileşim odasına geçerken koridordaki anomalileri temizle
                ClearAnomalies();
            }
            else
            {
                // 1. Oyuncunun tetikleyiciye göre yerel farkını alıyoruz
                Vector3 offset = player.position - sourceTrigger.position;

                // 2. YERE DÜŞME HASTALIĞINI ÇÖZEN KRİTİK SATIR:
                // Yükseklik (Y) offset'ini 0 yapıyoruz ki oyuncu dikeyde yerin altına çekilmesin!
                offset.y = 0; 

                // 3. Yeni pozisyonu hesapla
                Vector3 targetPos = targetPoint.position + offset;
                
                // 4. Yüksekliği oyuncunun o anki zemin seviyesine (veya targetPoint'in seviyesine) eşitle
                targetPos.y = startPoint.position.y; // Koridorun zemin yüksekliği

                player.position = targetPos;

                // ZAR ATMA VE ANOMALİ YÖNETİMİ
                hasAnomaly = anomalyManager.RollForAnomaly();

                if (hasAnomaly) ShowRandomAnomaly();
                else ClearAnomalies();
            }
            // Silüeti yerleştir
            if (silhouetteManager != null && silhouetteManager.gameObject.activeInHierarchy)
            {
                silhouetteManager.RepositionBehindPlayer(startPoint);
            }
        }
        finally
        {
            cc.enabled = true;
        }
    }

    // Seçilen rastgele bir test anomalisini aktif eder
    private void ShowRandomAnomaly()
    {
        // Önce her ihtimale karşı hepsini kapatalım
        ClearAnomalies();

        // Eğer listeye obje koymayı unuttuysak hata vermesin
        if (anomalyObjects.Length == 0) return; 

        // Listedeki küplerden rastgele birini seç
        int randomIndex = Random.Range(0, anomalyObjects.Length);
        anomalyObjects[randomIndex].SetActive(true);
        
        Debug.Log("Görsel Anomali Aktif Edildi: " + anomalyObjects[randomIndex].name);
    }

    // Sahnedeki tüm anomali objelerini gizler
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
        
        // Oyuncu evreyi geçip koridora döndüğünde, içinden çıktığı odayı bul ve KAPAT (FPS tasarrufu)
        int previousLevelIndex = (int)GameManager.Instance.currentLevel - 1;
        if(previousLevelIndex >= 0 && previousLevelIndex < interactionRooms.Length)
        {
            interactionRooms[previousLevelIndex].SetActive(false);
        }
        
        player.position = startPoint.position;
        hasAnomaly = false;
        
        // Yeni evre için koridora dönüldüğünde Crosshair UI'ını geri kapatıyoruz!
        player.GetComponent<PlayerController>().ToggleInteractionUI(false);
        cc.enabled = true;
        Debug.Log("Yeni evre başladı, koridora dönüldü.");
    }
}