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
    public int correctDecisionCount = 0; // �st �ste 6 do�ru karar sayac�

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

    private void InitializeGame()
    {
        // Oyuna başlarken her zaman 0'dan başlamak yerine SaveManager'a soruyoruz
        int savedLevelIndex = SaveManager.Instance.LoadGame();
        
        // Gelen sayıyı (0, 1, 2) tekrar Enum değerine (Denial, Anger) çeviriyoruz
        currentLevel = (GameLevel)savedLevelIndex;
        correctDecisionCount = 0;
        
        Debug.Log("Psychiatry Service Başladı. Mevcut Evre: " + currentLevel);
    }

    // Oyuncu do�ru karar verdi�inde tetiklenecek fonksiyon
    public void RegisterCorrectDecision()
    {
        // Eğer zaten 6'ya ulaştıysak, sayacı daha fazla artırma ve işlemi durdur.
        if (correctDecisionCount >= 6) return;

        correctDecisionCount++;
        Debug.Log("Doğru karar! Mevcut Sayaç: " + correctDecisionCount + "/6");

        if (correctDecisionCount == 6)
        {
            // 6 doğru karara ulaşıldığında bir sonraki evrenin etkileşim odasına geçiş yapılacak
            LoadInteractionRoom();
        }
    }

    // Observer in dinleyeceği sinyal
    public event Action OnWrongDecision; 

    // Observer pattern ile yanlış karar verildiğinde tetiklenecek olay
    public void RegisterWrongDecision()
    {
        // Eğer oyuncu anomaliyi kaçırır veya anomali yokken geri dönerse, sayaç sıfırlanır (0/6 olur)
        correctDecisionCount = 0; 
        Debug.Log("Yanlış karar! Sayaç sıfırlandı.");
        
        // Yanlış karar verildiğinde tüm dinleyicilere haber ver!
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
        FindAnyObjectByType<CorridorManager>().TeleportToCorridorStart();
    }
}