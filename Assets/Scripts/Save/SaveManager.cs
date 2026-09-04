using UnityEngine;
using System.IO; // Dosya okuma/yazma işlemleri

public class SaveManager : MonoBehaviour
{
    public static SaveManager Instance { get; private set; } // Singleton pattern
    private string saveFilePath;
    private readonly string encryptionKey = "CanPsychiatry2026Secret"; 
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        // persistentDataPath = AppData/LocalLow/)
        saveFilePath = Application.persistentDataPath + "/PsychiatryService_Save.json";
    }

    // XOR Şifreleme ve Çözme Fonksiyonu
    private string EncryptDecrypt(string data)
    {
        string result = "";
        for (int i = 0; i < data.Length; i++)
        {
            // Metindeki her bir harfi, şifreleme anahtarımızdaki harflerle matematiksel olarak karıştırır
            result += (char)(data[i] ^ encryptionKey[i % encryptionKey.Length]);
        }
        return result;
    }

    public void SaveGame(int levelIndex)
    {
        // 1. SaveData oluştur ve verileri içine koy
        SaveData dataToSave = new SaveData();
        dataToSave.currentLevelIndex = levelIndex;

        // 2. JSON formatında String e çevir
        string json = JsonUtility.ToJson(dataToSave, true);

        // 3. Şifreleme
        string encryptedData = EncryptDecrypt(json);

        // Direk ana dosyaya yazma, önce Temp e yaz.
        string tempFilePath = saveFilePath + ".tmp";
        
        try
        {
            // 1. Önce geçici dosyaya yazmayı dene
            File.WriteAllText(tempFilePath, encryptedData);

            // 2. Eğer başarıyla yazıldıysa, eski ana save dosyasını sil
            if (File.Exists(saveFilePath))
            {
                File.Delete(saveFilePath);
            }

            // 3. Yeni yazdığın geçici dosyanın adını, ana save dosyası olarak değiştir
            File.Move(tempFilePath, saveFilePath);
            
            Debug.Log("OYUN KAYDEDİLDİ! Kayıt Yeri: " + saveFilePath);
        }
        catch (System.Exception e)
        {
            Debug.LogError("Kayıt sırasında hata oluştu, eski dosya korundu: " + e.Message);
        }
    }

    public int LoadGame()
    {
        // Eğer daha önce kaydedilmiş bir dosya varsa:
        if (File.Exists(saveFilePath))
        {
            // 1. Dosyadaki stringi oku
            string encryptedData = File.ReadAllText(saveFilePath);

            // 2. Şifreli metni tekrar okunabilir JSON formatına geri çevir
            string json = EncryptDecrypt(encryptedData);

            // 2. Metni tekrar SaveData ya çevir
            SaveData loadedData = JsonUtility.FromJson<SaveData>(json);

            Debug.Log("KAYIT YÜKLENDİ! Kaldığın Evre İndeksi: " + loadedData.currentLevelIndex);
            return loadedData.currentLevelIndex;
        }
        else
        {
            Debug.Log("Kayıt dosyası bulunamadı, yeni oyun başlıyor.");
            return 0; // Kayıt yoksa 0 İnkar evresinden başla
        }
    }

    public bool HasSaveFile()
    {
        return File.Exists(saveFilePath);
    }
}