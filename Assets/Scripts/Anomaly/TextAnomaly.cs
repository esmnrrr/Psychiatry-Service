using UnityEngine;
using TMPro; 

// Inspector'da yazıları ve hedefleri alt alta şıkça gruplamak için
[System.Serializable]
public class TextChangeData
{
    public TextMeshPro targetText; // Değişecek 3D Text objesi
    public string anomalyString;   // Yeni yazacak olan ürkütücü metin
    [HideInInspector] public string originalString; // Orijinal metni hafızada tutar
}

public class TextAnomaly : AnomalyBase
{
    [Header("Çoklu Yazı Ayarları")]
    [Tooltip("Aynı anda değişecek yazıların listesi")]
    public TextChangeData[] textChanges;

    private void Awake()
    {
        // Oyun başlarken tüm orijinal yazıları sırayla hafızaya al
        foreach (var item in textChanges)
        {
            if (item.targetText != null)
            {
                item.originalString = item.targetText.text;
            }
        }
    }

    public override void ActivateAnomaly()
    {
        // Anomali tetiklendiğinde listedeki HER ŞEYİ aynı anda değiştir
        foreach (var item in textChanges)
        {
            if (item.targetText != null)
            {
                item.targetText.text = item.anomalyString;
            }
        }
    }

    public override void ResetAnomaly()
    {
        // Tur bittiğinde hepsini orijinal haline geri döndür
        foreach (var item in textChanges)
        {
            if (item.targetText != null)
            {
                item.targetText.text = item.originalString;
            }
        }
    }
}