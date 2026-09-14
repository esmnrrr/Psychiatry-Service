using UnityEngine;
using UnityEngine.SceneManagement; // Sahneler arası geçiş için şart
using UnityEngine.UI;

public class MainMenuController : MonoBehaviour
{
    [Header("Sahneler")]
    public string gameSceneName = "GameScene"; 

    [Header("Buton Referansları")]
    public Button continueButton;
    
    [Header("Paneller")]
    public GameObject settingsPanel;

    private void Start()
    {
        // 1. Ayarlar menüsü açıksa başlangıçta gizle
        if (settingsPanel != null) settingsPanel.SetActive(false);

        // 2. CONTINUE Butonu
        // Eğer kayıt dosyası yoksa Continue butonunu tıklanamaz yap.
        if (SaveManager.Instance != null && SaveManager.Instance.HasSaveFile())
        {
            continueButton.interactable = true;
        }
        else
        {
            continueButton.interactable = false;
        }
    }

    // CONTINUE BUTONUNA BAĞLANACAK FONKSİYON
    public void OnContinueClicked()
    {
        Debug.Log("Kayıtlı oyuna devam ediliyor...");
        // SaveManager zaten Awake içinde kendi dosyasını okuyor. 
        // Biz sadece ana oyun sahnesini yüklüyoruz.
        SceneManager.LoadScene(gameSceneName);
    }

    // NEW GAME BUTONUNA BAĞLANACAK FONKSİYON
    public void OnNewGameClicked()
    {
        Debug.Log("Yeni oyun başlatılıyor...");
        
        // Yeni oyuna basıldığında eski kaydı silip 0. evreden yeni kayıt oluşturuyoruz
        if (SaveManager.Instance != null)
        {
            SaveManager.Instance.SaveGame(0); 
        }
        
        SceneManager.LoadScene(gameSceneName);
    }

    // SETTINGS BUTONUNA BAĞLANACAK FONKSİYON
    public void OnSettingsClicked()
    {
        if (settingsPanel != null)
        {
            // Panel kapalıysa açar, açıksa kapatır (Toggle mantığı)
            settingsPanel.SetActive(!settingsPanel.activeSelf);
        }
    }

    // QUIT BUTONUNA BAĞLANACAK FONKSİYON
    public void OnQuitClicked()
    {
        Debug.Log("Oyundan Çıkıldı!");
        Application.Quit(); // Bu kod Unity Editöründe çalışmaz, sadece oyun Build alındığında oyunu kapatır.
    }
}