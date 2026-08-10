using UnityEngine;

public class CorridorManager : MonoBehaviour
{
    [Header("Işınlanma Noktası")]
    [SerializeField] private Transform startPoint; 
    [SerializeField] private Transform player;     

    [Header("Anomali Durumu (Test İçin)")]
    public bool hasAnomaly = false; 

    [Header("Etkileşim Odaları Işınlanma Noktaları")]
    [Tooltip("Sırasıyla: 0-İnkar, 1-Öfke, 2-Pazarlık, 3-Depresyon, 4-Kabullenme, 5-Gerçeklik")]
    [SerializeField] private Transform[] roomSpawnPoints; // Dizi (Array) haline getirdik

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
        
        TeleportPlayer();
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
        
        TeleportPlayer();
    }

    private void TeleportPlayer()
    {
        CharacterController cc = player.GetComponent<CharacterController>();
        cc.enabled = false;
        
        // EĞER SAYAÇ 6 OLDUYSA MEVCUT EVRENİN ODASINA IŞINLA
        if (GameManager.Instance.correctDecisionCount == 6)
        {
            // GameManager'daki enum'u (Denial=0, Anger=1 vs.) sayıya çeviriyoruz
            int currentLevelIndex = (int)GameManager.Instance.currentLevel;
            
            // O sayıdaki odaya ışınlıyoruz
            player.position = roomSpawnPoints[currentLevelIndex].position;
            
            // Odaya girildiğinde Crosshair UI'ını açıyoruz!
            player.GetComponent<PlayerController>().ToggleInteractionUI(true);
            
            Debug.Log("6 Doğru Karar! Oyuncu " + GameManager.Instance.currentLevel + " odasına ışınlandı.");
        }
        else
        {
            player.position = startPoint.position;
            hasAnomaly = false; 
        }
        cc.enabled = true;
    }

    public void TeleportToCorridorStart()
    {
        CharacterController cc = player.GetComponent<CharacterController>();
        cc.enabled = false;
        
        player.position = startPoint.position;
        hasAnomaly = false; 
        
        // Yeni evre için koridora dönüldüğünde Crosshair UI'ını geri kapatıyoruz!
        player.GetComponent<PlayerController>().ToggleInteractionUI(false);
        
        cc.enabled = true;
        Debug.Log("Yeni evre başladı, koridora dönüldü.");
    }
}




