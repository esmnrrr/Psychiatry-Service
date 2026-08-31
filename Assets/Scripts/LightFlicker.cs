using UnityEngine;
using System.Collections;

public class LightFlicker : MonoBehaviour
{
    private Light bulb;
    
    [Header("Titreme Ayarları")]
    public float minIntensity = 0f;
    public float maxIntensity = 3f;
    public float flickerSpeed = 0.15f;

    void Start()
    {
        bulb = GetComponent<Light>();
        StartCoroutine(FlickerRoutine());
    }

    private IEnumerator FlickerRoutine()
    {
        while (true)
        {
            // Işığın şiddetini rastgele değiştir
            bulb.intensity = Random.Range(minIntensity, maxIntensity);
            
            // Bir sonraki titremeye kadar rastgele bir milisaniye bekle
            yield return new WaitForSeconds(Random.Range(0.01f, flickerSpeed));
        }
    }
}