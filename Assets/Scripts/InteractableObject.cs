using UnityEngine;

public class InteractableObject : MonoBehaviour
{
    // Oyuncunun (PlayerController) E tuşuna basmasıyla tetiklenecek fonksiyon
    public void Interact()
    {
        Debug.Log("[InteractableObject] Level sonu objesiyle etkileşime geçildi. Yeni evreye geçiliyor...");
        GameManager.Instance.AdvanceToNextLevel();
    }
}