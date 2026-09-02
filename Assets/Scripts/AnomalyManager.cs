using UnityEngine;
using System.Collections.Generic;

public class AnomalyManager : MonoBehaviour
{
    [Header("Anomali Havuzu")]
    [Tooltip("Sahnede aktifleşmeyi bekleyen tüm anomali objeleri")]
    [SerializeField] private List<GameObject> anomalyList = new List<GameObject>();

    [Header("Şans ve Zar Ayarları")]
    [Tooltip("Oyunun başlangıç anomali ihtimali")]
    [SerializeField, Range(0, 100)] private int baseAnomalyChance = 20; 
    [Tooltip("Her boş koridorda şansın kaç artacağı")]
    [SerializeField, Range(0, 100)] private int chanceIncrementPerEmpty = 20; 
    private int currentAnomalyChance;

    [Header("Pity Timer (Şanssızlık Koruması)")]
    [SerializeField] private int maxConsecutiveAnomalies = 2; // Üst üste en fazla 2 anomali
    [SerializeField] private int maxConsecutiveEmpties = 3;   // Üst üste en fazla 3 boş koridor

    private int consecutiveAnomalies = 0;
    private int consecutiveEmpties = 0;
    private int lastAnomalyIndex = -1; 

    private void Awake()
    {
        currentAnomalyChance = baseAnomalyChance;
    }

    // LoopStateController bu fonksiyonu çağırıp "zarı at" der
    public bool RollForAnomaly()
    {
        // 1. KURAL: Üst üste çok fazla anomali geldiyse, zorunlu BOŞ ver
        if (consecutiveAnomalies >= maxConsecutiveAnomalies)
        {
            RegisterEmpty();
            return false; 
        }

        // 2. KURAL: Üst üste çok fazla boş koridor geldiyse, zorunlu ANOMALİ ver
        if (consecutiveEmpties >= maxConsecutiveEmpties)
        {
            RegisterAnomaly();
            return true; 
        }

        // 3. KURAL: Normal Zar Atışı
        bool isAnomaly = Random.Range(1, 101) <= currentAnomalyChance;

        if (isAnomaly) RegisterAnomaly();
        else RegisterEmpty();

        return isAnomaly;
    }

    private void RegisterAnomaly()
    {
        consecutiveAnomalies++;
        consecutiveEmpties = 0;
        currentAnomalyChance = baseAnomalyChance; // İhtimali sıfırla
        Debug.Log($"[AnomalyManager] 🎲 ZAR: ANOMALİ VAR! (Üst üste: {consecutiveAnomalies})");
    }

    private void RegisterEmpty()
    {
        consecutiveEmpties++;
        consecutiveAnomalies = 0;
        currentAnomalyChance += chanceIncrementPerEmpty; // İhtimali dinamik olarak artır
        Debug.Log($"[AnomalyManager] 🎲 ZAR: BOŞ KORİDOR. Sonraki ihtimal: %{currentAnomalyChance}");
    }

    public void SelectRandomAnomaly()
    {
        // Havuz boşsa çökme olmaması için güvenlik kilidi
        if (anomalyList == null || anomalyList.Count == 0) return;

        int randomIndex = Random.Range(0, anomalyList.Count);

        // Aynı anomalinin üst üste çıkmasını engelle (Havuzda 1'den fazla obje varsa)
        if (anomalyList.Count > 1)
        {
            while (randomIndex == lastAnomalyIndex)
            {
                randomIndex = Random.Range(0, anomalyList.Count);
            }
        }

        lastAnomalyIndex = randomIndex;
        anomalyList[randomIndex].SetActive(true); 
    }

    public void ClearAllAnomalies()
    {
        if (anomalyList == null) return;
        
        foreach (GameObject obj in anomalyList)
        {
            if (obj != null) obj.SetActive(false);
        }
    }
}