using UnityEngine;
using System.Collections;

public class LightFlicker : MonoBehaviour
{
    [Header("Işık Ayarları")]
    public Light pointLight; 
    public MeshRenderer bulbRenderer; 
    
    [Header("Materyaller")]
    public Material matAcik; 
    public Material matKapali; 

    [Header("Zamanlama Ayarları")]
    public float minAcikKalma = 1f;
    public float maxAcikKalma = 5f;
    public float titremeHizi = 0.1f;
    public int maksimumTitremeSayisi = 4;

    private void Start()
    {
        StartCoroutine(FlickerRoutine());
    }

    private IEnumerator FlickerRoutine()
    {
        while (true)
        {
            // Rastgele bir süre normal yanmaya devam et
            float normalYanmaSuresi = Random.Range(minAcikKalma, maxAcikKalma);
            SetLightState(true);
            yield return new WaitForSeconds(normalYanmaSuresi);

            // Titreme anı (Rastgele 1 ile 4 kez arası gidip gelme)
            int flickerCount = Random.Range(1, maksimumTitremeSayisi);
            for (int i = 0; i < flickerCount; i++)
            {
                SetLightState(false);
                yield return new WaitForSeconds(Random.Range(0.05f, titremeHizi)); // Çok kısa sön
                
                SetLightState(true);
                yield return new WaitForSeconds(Random.Range(0.05f, titremeHizi)); // Çok kısa yan
            }
        }
    }

    private void SetLightState(bool isON)
    {
        // Işığı aç/kapat
        if(pointLight != null) pointLight.enabled = isON;
        
        // Materyali parlak/sönük olarak değiştir
        if(bulbRenderer != null) 
            bulbRenderer.sharedMaterial = isON ? matAcik : matKapali;
    }
}