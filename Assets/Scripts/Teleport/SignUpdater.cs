using UnityEngine;
using TMPro;

public class SignUpdater : MonoBehaviour
{
    [Header("Tabela Ayarları")]
    [Tooltip("Sayıyı yazdıracağımız TextMeshPro bileşeni")]
    public TextMeshPro signText;

    private void OnEnable()
    {
        // Telsizden 'Evre Güncellendi' anonsu geldiğinde UpdateSign fonksiyonunu çalıştır
        GameEvents.OnStageUpdated += UpdateSign;
    }

    private void OnDisable()
    {
        GameEvents.OnStageUpdated -= UpdateSign;
    }

    private void UpdateSign(int currentStage)
    {
        if (signText != null)
        {
            // Exit 8 stili: Sadece sayıyı veya prefix+sayı şeklinde yazdır
            signText.text = currentStage.ToString();
        }
    }
}