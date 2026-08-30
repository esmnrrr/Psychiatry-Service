using UnityEngine;
using System.Collections.Generic;

public class AnomalyManager : MonoBehaviour
{
    [Header("Anomali Listesi")]
    [SerializeField] private List<GameObject> anomalyList = new List<GameObject>();

    [Header("Zar Ayarları")]
    [SerializeField] private int baseAnomalyChance = 20; // Başlangıç ihtimali %20
    private int currentAnomalyChance;

    [Header("İstatistiksel Denge (%20 Kuralı)")]
    [SerializeField] private int maxConsecutiveAnomalies = 2; // Üst üste en fazla 2 anomali
    [SerializeField] private int maxConsecutiveEmpties = 3;   // Üst üste en fazla 3 boş koridor

    private int consecutiveAnomalies = 0;
    private int consecutiveEmpties = 0;
    private int lastAnomalyIndex = -1; 

    private void Start()
    {
        currentAnomalyChance = baseAnomalyChance;
    }

    // CorridorManager tarafından her ışınlanmada çağrılacak zar atma fonksiyonu
    public bool RollForAnomaly()
    {
        // 1. KURAL: Üst üste çok fazla anomali geldiyse, zorunlu olarak BOŞ koridor ver
        if (consecutiveAnomalies >= maxConsecutiveAnomalies)
        {
            RegisterEmpty();
            return false; 
        }

        // 2. KURAL: Üst üste çok fazla boş koridor geldiyse, zorunlu olarak ANOMALİ ver
        if (consecutiveEmpties >= maxConsecutiveEmpties)
        {
            RegisterAnomaly();
            return true; 
        }

        // 3. KURAL: Normal Zar Atışı (1 ile 100 arası rastgele sayı)
        int roll = Random.Range(1, 101);
        bool isAnomaly = roll <= currentAnomalyChance;

        if (isAnomaly)
        {
            RegisterAnomaly();
        }
        else
        {
            RegisterEmpty();
        }

        return isAnomaly;
    }

    private void RegisterAnomaly()
    {
        consecutiveAnomalies++;
        consecutiveEmpties = 0;
        currentAnomalyChance = baseAnomalyChance; // Anomali çıkınca ihtimali tekrar %20'ye sıfırla
        Debug.Log("🎲 ZAR SONUCU: ANOMALİ VAR! (Üst üste: " + consecutiveAnomalies + ")");
    }

    private void RegisterEmpty()
    {
        consecutiveEmpties++;
        consecutiveAnomalies = 0;
        currentAnomalyChance += 20; // Her boş koridorda ihtimali %20 artır (40 -> 60 -> 80 vb.)
        Debug.Log("🎲 ZAR SONUCU: BOŞ KORİDOR. Bir sonraki anomali ihtimali: %" + currentAnomalyChance);
    }

    public void SelectRandomAnomaly()
    {
        // Liste henüz boşsa Unity'nin çökmemesi için ekstra bir güvenlik kilidi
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
        anomalyList[randomIndex].SetActive(true); 
    }

    public void ClearAllAnomalies()
    {
        foreach (GameObject obj in anomalyList)
        {
            if (obj != null) obj.SetActive(false);
        }
    }
}