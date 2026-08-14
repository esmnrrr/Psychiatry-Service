using UnityEngine;

public class TriggerEvent : MonoBehaviour
{
    // Kapı türlerini listeden seçebilmek için Enum oluşturduk
    public enum DoorType 
    { 
        AnaKoridor_IleriMorkapi, 
        AnaKoridor_GeriYesilKapi, 
        TabelaOdasi_CikisKapisi 
    }
    
    public DoorType doorType;
    public CorridorManager corridorManager;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (doorType == DoorType.AnaKoridor_IleriMorkapi) 
                corridorManager.OnMainForwardDoorEntered();
            else if (doorType == DoorType.AnaKoridor_GeriYesilKapi) 
                corridorManager.OnMainBackwardDoorEntered();
            else if (doorType == DoorType.TabelaOdasi_CikisKapisi) 
                corridorManager.OnSignRoomExitEntered();
        }
    }
}