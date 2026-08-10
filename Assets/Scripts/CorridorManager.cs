using UnityEngine;

public class CorridorManager : MonoBehaviour
{
    [Header("Işınlanma Noktası")]
    [SerializeField] private Transform startPoint; 
    [SerializeField] private Transform player;     

    [Header("Anomali Durumu (Test İçin)")]
    public bool hasAnomaly = false; 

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
        // CharacterController varken ışınlanma yaparken bileşeni anlık kapatmak gerekir
        CharacterController cc = player.GetComponent<CharacterController>();
        cc.enabled = false;
        
        player.position = startPoint.position;
        
        cc.enabled = true;
        Debug.Log("Oyuncu koridorun başına ışınlandı.");
    }
}