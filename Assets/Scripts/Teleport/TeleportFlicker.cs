using UnityEngine;
using System.Collections;

public class TeleportFlicker : MonoBehaviour
{
    [Header("Start Point teki Florasanlar")]
    public Renderer[] fluorescentRenderers;

    [Header("Titreme Ayarları")]
    public float maxIntensity = 3f;
    [Tooltip("Titreme olayının toplam süresi")]
    public float flickerDuration = 1f;
    public float flickerSpeed = 0.05f;

    [Header("Ses")]
    public AudioSource flickerAudio;

    // Her florasanın kendi kopyalanmış materyalini ve orijinal rengini tutacağımız diziler
    private Material[] instancedMaterials;
    private Color[] baseColors;

    private void Start()
    {
        if (fluorescentRenderers.Length == 0) return;

        instancedMaterials = new Material[fluorescentRenderers.Length];
        baseColors = new Color[fluorescentRenderers.Length];

        for (int i = 0; i < fluorescentRenderers.Length; i++)
        {
            // .material komutu Unity'de materyali klonlar, böylece sadece bu obje etkilenir
            instancedMaterials[i] = fluorescentRenderers[i].material;
            
            // Orijinal parlak rengi (Emission Color) hafızaya alıyoruz
            if (instancedMaterials[i].HasProperty("_EmissionColor"))
            {
                baseColors[i] = instancedMaterials[i].GetColor("_EmissionColor");
            }
        }
    }

    private void OnEnable() => GameEvents.OnPlayerTeleported += TriggerFlicker;
    private void OnDisable() => GameEvents.OnPlayerTeleported -= TriggerFlicker;

    private void TriggerFlicker()
    {
        if (fluorescentRenderers == null || fluorescentRenderers.Length == 0) return;
        StartCoroutine(FlickerRoutine());
    }

    private IEnumerator FlickerRoutine()
    {
        // 1. Rastgele BİR florasan seç
        int randomIndex = Random.Range(0, fluorescentRenderers.Length);
        Material targetMat = instancedMaterials[randomIndex];
        Color originalColor = baseColors[randomIndex];

        // 2. Varsa cızırtı sesini çal
        if (flickerAudio != null) flickerAudio.Play();

        // 3. Sadece belirlenen süre boyunca titret
        float timer = 0f;
        while (timer < flickerDuration)
        {
            // 0 ile maxIntensity arasında rastgele parlaklık
            float randomIntensity = Random.Range(0f, maxIntensity);
            
            // Seçilen materyalin rengini anlık olarak değiştir
            targetMat.SetColor("_EmissionColor", originalColor * randomIntensity);

            float waitTime = Random.Range(0.01f, flickerSpeed);
            yield return new WaitForSeconds(waitTime);
            timer += waitTime;
        }

        // 4. İllüzyon bitti, materyalin rengini kesin olarak eski (tam parlak) haline getir
        targetMat.SetColor("_EmissionColor", originalColor);
    }
}