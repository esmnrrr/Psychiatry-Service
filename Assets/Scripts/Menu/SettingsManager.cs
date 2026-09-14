using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SettingsManager : MonoBehaviour
{
    [Header("UI Referansları")]
    public Slider volumeSlider;
    public Slider sensitivitySlider;
    public Toggle fullscreenToggle;

    private void Start()
    {
        // 1. Oyun açıldığında eski ayarları yükle (Yoksa varsayılan değerleri kullan)
        // Ses için varsayılan 1 (Maksimum), Hassasiyet için 2, Tam Ekran için 1 (Açık)
        volumeSlider.value = PlayerPrefs.GetFloat("MasterVolume", 1f);
        sensitivitySlider.value = PlayerPrefs.GetFloat("MouseSensitivity", 2f);
        fullscreenToggle.isOn = PlayerPrefs.GetInt("Fullscreen", 1) == 1;

        // 2. Ayarlar değiştikçe fonksiyonları anında tetiklemesi için dinleyici ekle
        volumeSlider.onValueChanged.AddListener(SetVolume);
        sensitivitySlider.onValueChanged.AddListener(SetSensitivity);
        fullscreenToggle.onValueChanged.AddListener(SetFullscreen);
        
        // Başlangıçta ses seviyesini uygula
        AudioListener.volume = volumeSlider.value;
    }

    public void SetVolume(float volume)
    {
        AudioListener.volume = volume; // Tüm oyunun ana sesini kısar/açar
        PlayerPrefs.SetFloat("MasterVolume", volume); // Hafızaya kaydet
    }

    public void SetSensitivity(float sensitivity)
    {
        // Karakterin kamera kontrol kodu (MouseLook) bu değeri PlayerPrefs üzerinden okuyacak
        PlayerPrefs.SetFloat("MouseSensitivity", sensitivity);
    }

    public void SetFullscreen(bool isFullscreen)
    {
        Screen.fullScreen = isFullscreen;
        PlayerPrefs.SetInt("Fullscreen", isFullscreen ? 1 : 0); // bool değerini int olarak (1/0) kaydederiz
    }
}