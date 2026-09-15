using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenuManager : MonoBehaviour
{
    [Header("Arayüz ve Efektler")]
    public GameObject pauseMenuUI; // Tüm Duraklatma Menüsü (Canvas)
    public GameObject pauseButtonsPanel; // Sadece Continue, Settings, Main Menu butonları
    public GameObject settingsPanel; // Prefab'den gelen Ayarlar Paneli
    public GameObject pauseBlurVolume;

    private bool isPaused = false;

    void Start()
    {
        pauseMenuUI.SetActive(false);
        if (settingsPanel != null) settingsPanel.SetActive(false);
        if (pauseBlurVolume != null) pauseBlurVolume.SetActive(false);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused) Resume();
            else Pause();
        }
    }

    public void Resume()
    {
        pauseMenuUI.SetActive(false);
        if (settingsPanel != null) settingsPanel.SetActive(false);
        if (pauseBlurVolume != null) pauseBlurVolume.SetActive(false);
        
        Time.timeScale = 1f; 
        isPaused = false;
        Cursor.lockState = CursorLockMode.Locked; 
        Cursor.visible = false;

        // Oyuna dönerken oyuncuyu bul ve yeni ayarları çekmesini sağla
        PlayerController player = FindAnyObjectByType<PlayerController>();
        if (player != null)
        {
            player.LoadSettings();
        }
    }

    private void Pause()
    {
        pauseMenuUI.SetActive(true);
        pauseButtonsPanel.SetActive(true); // Ana butonları göster
        if (settingsPanel != null) settingsPanel.SetActive(false); // Ayarları gizle
        if (pauseBlurVolume != null) pauseBlurVolume.SetActive(true);
        
        Time.timeScale = 0f; 
        isPaused = true;
        Cursor.lockState = CursorLockMode.None; 
        Cursor.visible = true;
    }

    public void OpenSettings()
    {
        pauseButtonsPanel.SetActive(false);
        settingsPanel.SetActive(true);
    }

    public void CloseSettings()
    {
        settingsPanel.SetActive(false);
        pauseButtonsPanel.SetActive(true);
    }

    public void LoadMainMenu()
    {
        Time.timeScale = 1f; 
        SceneManager.LoadScene("MainMenu"); 
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}