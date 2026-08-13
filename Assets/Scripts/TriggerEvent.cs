// using UnityEngine;

// public class TriggerEvent : MonoBehaviour
// {
//     public bool isForwardDoor;
//     public CorridorManager corridorManager;

//     private void OnTriggerEnter(Collider other)
//     {
//         if (other.CompareTag("Player"))
//         {
//             if (isForwardDoor)
//                 corridorManager.OnForwardTriggerEntered();
//             else
//                 corridorManager.OnBackwardTriggerEntered();
//         }
//     }
// }




using UnityEngine;

public class TriggerEvent : MonoBehaviour
{
    // Tetikleyici türlerini belirliyoruz
    public enum TriggerType 
    { 
        Sayac2_Ileri, 
        Sayac1_Geri, 
        Trigger2_Ust, 
        Trigger1_Alt 
    }
    
    public TriggerType type;
    public CorridorManager manager;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (type == TriggerType.Sayac2_Ileri) manager.OnSayac2Entered();
            else if (type == TriggerType.Sayac1_Geri) manager.OnSayac1Entered();
            else if (type == TriggerType.Trigger2_Ust) manager.OnTrigger2Entered();
            else if (type == TriggerType.Trigger1_Alt) manager.OnTrigger1Entered();
        }
    }
}