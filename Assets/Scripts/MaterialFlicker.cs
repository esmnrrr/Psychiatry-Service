using UnityEngine;
using System.Collections;

public class MaterialFlicker : MonoBehaviour
{
    private Material mat;
    private Color baseColor;

    [Header("Titreme Ayarları")]
    public float maxIntensity = 3f;
    public float flickerSpeed = 0.15f;

    void Start()
    {
        // Objenin üzerindeki materyali alıyoruz
        mat = GetComponent<Renderer>().material;
        
        // Inspector'da ayarladığın o buzul yeşili rengi hafızaya alıyoruz
        if (mat.HasProperty("_EmissionColor"))
        {
            // Unity'nin HDR renk çarpanını sıfırlayıp sadece ham rengi alıyoruz
            baseColor = mat.GetColor("_EmissionColor"); 
            // Eğer renk çok patlak geliyorsa normalize edebiliriz, ancak şimdilik direkt alıyoruz.
        }
        
        StartCoroutine(FlickerRoutine());
    }

    private IEnumerator FlickerRoutine()
    {
        while (true)
        {
            // 0 (Karanlık) ile maxIntensity (Senin verdiğin 3 değeri) arasında rastgele bir şiddet seç
            float randomIntensity = Random.Range(0f, maxIntensity);
            
            // Rengi yeni şiddetle çarpıp materyalin Emission kanalına geri gönder
            mat.SetColor("_EmissionColor", baseColor * randomIntensity);
            
            // Bir sonraki cızırdamaya kadar bekle
            yield return new WaitForSeconds(Random.Range(0.01f, flickerSpeed));
        }
    }
}