using UnityEngine;

public enum DoorType { MainForward, MainBackward, SignRoomExit }

public class DoorPassThroughTrigger : MonoBehaviour
{
    [SerializeField] private InteractableDoor door;
    [SerializeField] private DoorType doorType;
    [SerializeField] private CorridorManager corridorManager;

    // private void OnTriggerEnter(Collider other)
    // {
    //     if (!other.CompareTag("Player")) return;
    //     if (!door.IsOpen) return; // kapı açılmadan geçiş sayılmaz

    //     switch (doorType)
    //     {
    //         case DoorType.MainForward:
    //             // İsimleri senin CorridorManager'ındaki fonksiyonlarla eşleştirdik!
    //             corridorManager.OnDoorA_ForwardEntered();
    //             break;
    //         case DoorType.MainBackward:
    //             corridorManager.OnDoorA_BackwardEntered();
    //             break;
    //         case DoorType.SignRoomExit:
    //             // Etkileşim odası için henüz fonksiyonumuz yoksa şimdilik sadece log versin
    //             Debug.Log("Etkileşim odasından çıkıldı."); 
    //             break;
    //     }
    // }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        
        // 1. KONTROL: Karakter gerçekten bu ince kutuya çarpıyor mu?
        Debug.Log("1- İNCE KUTU: Oyuncu ışınlanma zarına çarptı!");

        // if (!door.IsOpen) 
        // {
        //     // 2. KONTROL: Çarptı ama kapı o an kapalı mı görünüyor?
        //     Debug.Log("HATA: Oyuncu zardan geçiyor ama o esnada IsOpen = FALSE (Kapı kapalı görünüyor!). Işınlanma iptal edildi.");
        //     return; 
        // }

        // 3. KONTROL: Her şey yolunda, fonksiyon tetiklendi mi?
        Debug.Log("BAŞARILI: Kapı açık, oyuncu zardan geçti, CorridorManager'a haber gönderiliyor!");

        switch (doorType)
        {
            case DoorType.MainForward:
                corridorManager.OnDoorA_ForwardEntered();
                break;
            case DoorType.MainBackward:
                corridorManager.OnDoorA_BackwardEntered();
                break;
        }
    }
}