using UnityEngine;
using UnityEngine.SceneManagement; 
using UnityEngine.UI;

public class MainMenuController : MonoBehaviour
{
    [Header("Sahneler")]
    public string gameSceneName = "GameScene"; 

    [Header("Paneller")]
    [Tooltip("Continue, New Game gibi ana butonların bulunduğu panel/obje")]
    public GameObject mainMenuPanel; 
    [Tooltip("Ses ve hassasiyet ayarlarının bulunduğu panel")]
    public GameObject settingsPanel;

    [Header("Buton Referansları")]
    public Button continueButton;

    private void Start()
    {
        // 1. Oyun başladığında kesinlikle Ana Menü açık, Ayarlar kapalı olmalı
        if (mainMenuPanel != null) mainMenuPanel.SetActive(true);
        if (settingsPanel != null) settingsPanel.SetActive(false);

        // 2. CONTINUE Butonu
        if (SaveManager.Instance != null && SaveManager.Instance.HasSaveFile())
        {
            continueButton.interactable = true;
        }
        else
        {
            continueButton.interactable = false;
        }
    }

    public void OnContinueClicked()
    {
        Debug.Log("Kayıtlı oyuna devam ediliyor...");
        SceneManager.LoadScene(gameSceneName);
    }

    public void OnNewGameClicked()
    {
        Debug.Log("Yeni oyun başlatılıyor...");
        if (SaveManager.Instance != null)
        {
            SaveManager.Instance.SaveGame(0); 
        }
        SceneManager.LoadScene(gameSceneName);
    }

    // AYARLAR BUTONUNA BASILINCA ÇALIŞIR
    public void OnSettingsClicked()
    {
        // Ana butonları gizle, Ayarlar panelini göster
        if (mainMenuPanel != null) mainMenuPanel.SetActive(false);
        if (settingsPanel != null) settingsPanel.SetActive(true);
    }

    // YENİ: GERİ (BACK) BUTONUNA BASILINCA ÇALIŞIR
    public void OnBackClicked()
    {
        // Ayarlar panelini gizle, Ana butonları geri göster
        if (settingsPanel != null) settingsPanel.SetActive(false);
        if (mainMenuPanel != null) mainMenuPanel.SetActive(true);
    }

    public void OnQuitClicked()
    {
        Debug.Log("Oyundan Çıkıldı!");
        Application.Quit(); 
    }
}