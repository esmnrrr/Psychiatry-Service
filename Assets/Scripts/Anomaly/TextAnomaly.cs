using UnityEngine;
using TMPro; 

public class TextAnomaly : AnomalyBase
{
    [Header("Yazı Ayarları")]
    [Tooltip("İçeriği değişecek olan 3D Text objesi")]
    public TextMeshPro targetText; 
    
    [Tooltip("Anomali anında ekranda belirecek olan yeni yazı")]
    public string anomalyString; 

    private string originalString;

    private void Awake()
    {
        // Oyun başlarken hastanin/odanın gerçek adını hafızaya al
        if (targetText != null)
        {
            originalString = targetText.text; 
        }
    }

    public override void ActivateAnomaly()
    {
        // Anomali tetiklendiğinde yazıyı değiştir
        if (targetText != null)
        {
            targetText.text = anomalyString; 
        }
    }

    public override void ResetAnomaly()
    {
        // Döngü bittiğinde veya anomali sıfırlandığında orijinal isme geri dön
        if (targetText != null)
        {
            targetText.text = originalString; 
        }
    }
}