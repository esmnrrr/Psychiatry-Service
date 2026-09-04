using UnityEngine;
using System.Collections.Generic;

public class AnomalyManager : MonoBehaviour
{
    [Header("Anomali Havuzu")]
    [Tooltip("Sahnede aktifleşmeyi bekleyen tüm anomali scriptleri")]
    [SerializeField] private List<AnomalyBase> anomalyList = new List<AnomalyBase>(); 

    [Header("Şans ve Zar Ayarları")]
    [SerializeField, Range(0, 100)] private int baseAnomalyChance = 20; 
    [SerializeField, Range(0, 100)] private int chanceIncrementPerEmpty = 20; 
    private int currentAnomalyChance;

    [Header("Pity Timer")]
    [SerializeField] private int maxConsecutiveAnomalies = 2; 
    [SerializeField] private int maxConsecutiveEmpties = 3; 

    private int consecutiveAnomalies = 0;
    private int consecutiveEmpties = 0;
    private int lastAnomalyIndex = -1; 

    private void Awake() => currentAnomalyChance = baseAnomalyChance;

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

    // Aynı anomalinin üst üste çıkmasını engelle (Havuzda 1'den fazla obje varsa)
    public void SelectRandomAnomaly()
    {
        if (anomalyList == null || anomalyList.Count == 0) return;

        int randomIndex = Random.Range(0, anomalyList.Count);

        if (anomalyList.Count > 1)
        {
            while (randomIndex == lastAnomalyIndex)
            {
                randomIndex = Random.Range(0, anomalyList.Count);
            }
        }

        lastAnomalyIndex = randomIndex;
        anomalyList[randomIndex].ActivateAnomaly(); 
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