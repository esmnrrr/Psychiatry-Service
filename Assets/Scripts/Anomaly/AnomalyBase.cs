using UnityEngine;

public abstract class AnomalyBase : MonoBehaviour
{
    // Her anomali kendi başlama şeklini bu fonksiyonda tanımlayacak
    public abstract void ActivateAnomaly();
    
    // Döngü sıfırlandığında her anomali kendini eski haline döndürecek
    public abstract void ResetAnomaly();
}