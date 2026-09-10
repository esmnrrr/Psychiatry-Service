using UnityEngine;
using System.Collections;

public class LightFlicker : MonoBehaviour
{
    [Header("Davranış (State)")]
    [Tooltip("İşaretlenirse bu florasan düzenli aralıklarla kriz geçirir (Ara koridorlar için).")]
    public bool surekliBozukMu = false;
    
    [Tooltip("Sürekli bozuk florasanın iki kriz arasındaki sessiz bekleme süresi (Üstlerinin istediği 3 saniye)")]
    public float bozukBeklemeSuresi = 3f;

    [Header("Işık & Materyal")]
    public Light pointLight; 
    public MeshRenderer bulbRenderer; 
    public Material matAcik; 
    public Material matKapali; 

    [Header("Zamanlama (Normal Florasanlar)")]
    public float minAcikKalma = 1f;
    public float maxAcikKalma = 5f;

    private Coroutine aktifRutin;

    private void Start()
    {
        aktifRutin = StartCoroutine(FlickerRoutine());
    }

    private IEnumerator FlickerRoutine()
    {
        while (true)
        {
            // YENİ MANTIK: Sürekli bozuksa kesin olarak senin belirlediğin süreyi (3 sn) bekler. 
            // Normal florasansa eski sistem 1-5 sn arası rastgele bekler.
            float beklemeSuresi = surekliBozukMu ? bozukBeklemeSuresi : Random.Range(minAcikKalma, maxAcikKalma);
            
            SetLightState(true);
            yield return new WaitForSeconds(beklemeSuresi);

            // "Diz diz diz" ritmi: 3 veya 4 kez titreme (Çok fazla titremeyi engelledik)
            int flickerCount = surekliBozukMu ? Random.Range(3, 5) : Random.Range(1, 3);
            
            for (int i = 0; i < flickerCount; i++)
            {
                SetLightState(false);
                // Epilepsi riskini azaltmak için titreme hızını (0.02'den 0.08'e çektik) biraz yumuşattık
                yield return new WaitForSeconds(Random.Range(0.08f, 0.12f)); 
                
                SetLightState(true);
                yield return new WaitForSeconds(Random.Range(0.05f, 0.1f)); 
            }
        }
    }

    private void SetLightState(bool isON)
    {
        if(pointLight != null) pointLight.enabled = isON;
        if(bulbRenderer != null) bulbRenderer.sharedMaterial = isON ? matAcik : matKapali;
    }

    // TELEPORT MASKESİ
    public void ExecuteTeleportBlackout(float duration)
    {
        if (aktifRutin != null) StopCoroutine(aktifRutin);
        aktifRutin = StartCoroutine(TeleportBlackoutRoutine(duration));
    }

    private IEnumerator TeleportBlackoutRoutine(float duration)
    {
        SetLightState(false);
        yield return new WaitForSeconds(0.2f); 

        float timer = 0.2f;
        while (timer < duration)
        {
            SetLightState(true);
            yield return new WaitForSeconds(Random.Range(0.05f, 0.1f));
            SetLightState(false);
            yield return new WaitForSeconds(Random.Range(0.05f, 0.1f));
            timer += 0.15f;
        }

        SetLightState(true);
        aktifRutin = StartCoroutine(FlickerRoutine());
    }
}