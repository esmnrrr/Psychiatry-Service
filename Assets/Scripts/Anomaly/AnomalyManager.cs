using UnityEngine;
using System.Collections.Generic;

// Inspector'da levelleri alt alta şık bir şekilde görmemizi sağlayacak özel sınıf
[System.Serializable]
public class LevelAnomalyPool
{
    public string levelName; 
    public List<AnomalyBase> anomaliesForThisLevel;
}
public class AnomalyManager : MonoBehaviour
{
    [Header("Level Anomali Havuzları")]
    [Tooltip("Oyunundaki tüm levelleri ve onların anomalilerini buraya ekle")]
    [SerializeField] private List<AnomalyBase> anomalyList = new List<AnomalyBase>();

    // Oyuncunun bu turda karşılaşabileceği, henüz görmediği anomalilerin tutulduğu torba
    private List<AnomalyBase> availableAnomalies = new List<AnomalyBase>(); 

    [Header("Şans ve Zar Ayarları")]
    [SerializeField, Range(0, 100)] private int baseAnomalyChance = 20; 
    [SerializeField, Range(0, 100)] private int chanceIncrementPerEmpty = 20; 
    private int currentAnomalyChance;

    [Header("Pity Timer")]
    [SerializeField] private int maxConsecutiveAnomalies = 2; 
    [SerializeField] private int maxConsecutiveEmpties = 3; 

    private int consecutiveAnomalies = 0;
    private int consecutiveEmpties = 0;

    private void Awake()
    {
        currentAnomalyChance = baseAnomalyChance;
        ResetAnomalyPool(); // Oyun başında torbayı doldur
    }

    // Ana listedeki her şeyi çekiliş torbasına kopyalar
    private void ResetAnomalyPool()
    {
        availableAnomalies.Clear();
        availableAnomalies.AddRange(anomalyList);
    }

    public bool RollForAnomaly()
    {
        if (consecutiveAnomalies >= maxConsecutiveAnomalies)
        {
            RegisterEmpty();
            return false; 
        }

        if (consecutiveEmpties >= maxConsecutiveEmpties)
        {
            RegisterAnomaly();
            return true; 
        }

        bool isAnomaly = Random.Range(1, 101) <= currentAnomalyChance;
        if (isAnomaly) RegisterAnomaly();
        else RegisterEmpty();

        return isAnomaly;
    }

    private void RegisterAnomaly()
    {
        consecutiveAnomalies++;
        consecutiveEmpties = 0;
        currentAnomalyChance = baseAnomalyChance;
        Debug.Log($"[AnomalyManager] ZAR: ANOMALİ VAR! (Üst üste: {consecutiveAnomalies})");
    }

    private void RegisterEmpty()
    {
        consecutiveEmpties++;
        consecutiveAnomalies = 0;
        currentAnomalyChance += chanceIncrementPerEmpty;
        Debug.Log($"[AnomalyManager] ZAR: BOŞ KORİDOR. Sonraki ihtimal: %{currentAnomalyChance}");
    }

    public void SelectRandomAnomaly()
    {
        // Eğer torbada anomali kalmadıysa ne olacak?
        if (availableAnomalies.Count == 0)
        {
            Debug.LogWarning("Tüm anomaliler tüketildi! Havuz sıfırlanıyor...");
            ResetAnomalyPool(); 
            // Tasarım kararı: İstersen burada havuzu sıfırlamak yerine oyunu bitirebilir veya final eventi tetikleyebilirsin.
        }

        int randomIndex = Random.Range(0, availableAnomalies.Count);
        AnomalyBase selectedAnomaly = availableAnomalies[randomIndex];

        // SEÇİLEN ANOMALİYİ TORBADAN ÇIKAR (Bir daha gelmemesi için anahtar nokta)
        availableAnomalies.RemoveAt(randomIndex);

        selectedAnomaly.ActivateAnomaly(); 
    }

    public void ClearAllAnomalies()
    {
        if (anomalyList == null) return;
        
        foreach (AnomalyBase anomaly in anomalyList)
        {
            if (anomaly != null) anomaly.ResetAnomaly();
        }
    }
}