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

    // Oyuncu yanl�� karar verdi�inde tetiklenecek fonksiyon
    public void RegisterWrongDecision()
    {
        // E�er oyuncu anomaliyi ka��r�r veya anomali yokken geri d�nerse, saya� s�f�rlan�r (0/6 olur)
        correctDecisionCount = 0;
        Debug.Log("Yanl�� karar! Saya� s�f�rland�.");

        // Burada Observer deseni ile karanl�k sil�ete "Bir ad�m yakla�!" mesaj� g�nderece�iz.
        // OnWrongDecision?.Invoke(); gibi bir event yap�s� kuraca��z.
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