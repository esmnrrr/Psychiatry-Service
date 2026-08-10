using UnityEngine;

public class InteractableObject : MonoBehaviour
{
    public void Interact()
    {
        Debug.Log("Etkilesim dogru yapildi, evre kırıldı...");
        GameManager.Instance.AdvanceToNextLevel();
    }
}