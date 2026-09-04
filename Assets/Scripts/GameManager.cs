using UnityEngine;
using System;

public class GameManager : MonoBehaviour
{
    // Singleton Pattern
    public static GameManager Instance { get; private set; }

    // State Machine 
    public enum GameLevel
    {
        Denial,      
        Anger,       
        Bargaining,  
        Depression,  
        Acceptance,  
        Reality      
    }

    [Header("Game States")]
    public GameLevel currentLevel;

    [Header("Core Loop Mechanics")]
    public int correctDecisionCount = 0; // ust uste dogru karar sayisi, 6'ya ulasinca bir sonraki evreye gecilecek

    private void Awake()
    {
        // Singleton mant���n� uyguluyoruz
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject); // E�er zaten bir GameManager varsa, yenisini yok et.
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject); // Sahneler aras� ge�i�lerde GameManager'�n silinmesini engeller.
    }

    private void Start()
    {
        InitializeGame();
    }

    public bool isTutorialCompleted = false; 
    private void InitializeGame()
    {
        int savedLevelIndex = SaveManager.Instance.LoadGame();
        currentLevel = (GameLevel)savedLevelIndex;
        correctDecisionCount = 0;
        
        // EĞER OYUNCU KAYITLI BİR OYUNDAN (2. VEYA 3. EVREDEN) GELİYORSA ÖĞRETİCİYİ ATLA
        if (savedLevelIndex > 0) isTutorialCompleted = true;
        else isTutorialCompleted = false; // Yeni oyuna başlıyorsa öğretici aktif
        
        Debug.Log("Psychiatry Service Başladı. Mevcut Evre: " + currentLevel);
    }

    public void RegisterCorrectDecision()
    {
        // ÖĞRETİCİ TUR (TUR 0) MANTIĞI
        if (!isTutorialCompleted)
        {
            isTutorialCompleted = true; // Öğreticiyi bitir ve kilitle
            Debug.Log("Ezberleme (Öğretici) turu bitti! Gerçek test başlıyor.");
            return; // DİKKAT: Sayacı artırmadan çıkıyoruz! Tabela 0 kalacak.
        }

        if (correctDecisionCount >= 6) return;

        correctDecisionCount++;
        Debug.Log("Doğru karar! Mevcut Sayaç: " + correctDecisionCount + "/6");

        if (correctDecisionCount == 6)
        {
            LoadInteractionRoom();
        }
    }

       // Observer in dinleyeceği sinyal
    public event Action OnWrongDecision; 
    public void RegisterWrongDecision()
    {
        // Eğer oyuncu öğretici turda panik yapıp geri dönerse (yanlış yaparsa) ceza verme
        if (!isTutorialCompleted) return; 

        correctDecisionCount = 0; 
        Debug.Log("Yanlış karar! Sayaç sıfırlandı.");
        OnWrongDecision?.Invoke();
    }

    private void LoadInteractionRoom()
    {
        Debug.Log(currentLevel + " evresinin sonundaki etkile�im odas�na ula��ld�!");
        // sahne y�kleme i�lemleri
    }

    public void AdvanceToNextLevel()
    {
        currentLevel++; // Evreyi bir sonraki seviyeye gecir
        correctDecisionCount = 0; // Yeni bölüm için sayacı sıfırla
        
        Debug.Log("Evre başarıyla geçildi! Yeni Evre: " + currentLevel);

        SaveManager.Instance.SaveGame((int)currentLevel); // Her bölüm sonundaki etkileşim odasında Auto-Save alıyoruz! 

        // Oyuncuyu yeni evrenin başlangıcına ışınla
        FindAnyObjectByType<LoopStateController>().TeleportToCorridorStart();
    }
}