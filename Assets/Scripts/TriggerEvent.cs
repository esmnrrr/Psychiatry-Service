using UnityEngine;

public class TriggerEvent : MonoBehaviour
{
    public bool isForwardDoor;
    public CorridorManager corridorManager;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (isForwardDoor)
                corridorManager.OnForwardTriggerEntered();
            else
                corridorManager.OnBackwardTriggerEntered();
        }
    }
}