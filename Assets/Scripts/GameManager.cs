using UnityEngine;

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
    public int correctDecisionCount = 0; // Üst üste 6 doðru karar sayacý

    private void Awake()
    {
        // Singleton mantýðýný uyguluyoruz
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject); // Eðer zaten bir GameManager varsa, yenisini yok et.
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject); // Sahneler arasý geçiþlerde GameManager'ýn silinmesini engeller.
    }

    private void Start()
    {
        InitializeGame();
    }

    private void InitializeGame()
    {
        // Oyun her baþladýðýnda 1. Ýnkar evresinden baþlar
        currentLevel = GameLevel.Denial;
        correctDecisionCount = 0;

        Debug.Log("Psychiatry Service Baþladý. Mevcut Evre: " + currentLevel);
    }

    // Oyuncu doðru karar verdiðinde tetiklenecek fonksiyon
    public void RegisterCorrectDecision()
    {
        correctDecisionCount++;
        Debug.Log("Doðru karar! Mevcut Sayaç: " + correctDecisionCount + "/6");

        if (correctDecisionCount >= 6)
        {
            // 6 doðru karara ulaþýldýðýnda bir sonraki evrenin etkileþim odasýna geçiþ yapýlacak
            LoadInteractionRoom();
        }
    }

    // Oyuncu yanlýþ karar verdiðinde tetiklenecek fonksiyon
    public void RegisterWrongDecision()
    {
        // Eðer oyuncu anomaliyi kaçýrýr veya anomali yokken geri dönerse, sayaç sýfýrlanýr (0/6 olur)
        correctDecisionCount = 0;
        Debug.Log("Yanlýþ karar! Sayaç sýfýrlandý.");

        // Burada Observer deseni ile karanlýk silüete "Bir adým yaklaþ!" mesajý göndereceðiz.
        // OnWrongDecision?.Invoke(); gibi bir event yapýsý kuracaðýz.
    }

    private void LoadInteractionRoom()
    {
        Debug.Log(currentLevel + " evresinin sonundaki etkileþim odasýna ulaþýldý!");
        // sahne yükleme iþlemleri
    }
}