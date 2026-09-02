using UnityEngine;

public enum DoorType { MainForward, MainBackward, SignRoomExit }

public class DoorPassThroughTrigger : MonoBehaviour
{
    [SerializeField] private InteractableDoor door;
    [SerializeField] private DoorType doorType;
    [SerializeField] private CorridorManager corridorManager;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        switch (doorType)
        {
            case DoorType.MainForward:
                corridorManager.OnDoorA_ForwardEntered(transform);
                break;
            case DoorType.MainBackward:
                corridorManager.OnDoorA_BackwardEntered(transform);
                break;
        }
    }
}