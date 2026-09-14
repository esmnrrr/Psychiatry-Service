using UnityEngine;
using System.Collections;

public class SilhouetteJumpscare : MonoBehaviour
{
    [Header("Animasyon ve Görsel")]
    public Animator silhouetteAnimator;
    public GameObject scaryFaceModel; 
    public GameObject normalModel;

    [Header("Efektler ve Kamera")]
    public AudioSource jumpscareAudio;
    public Camera mainCamera;
    
    [Header("Zamanlama Ayarları")]
    [Tooltip("Yelling (Bağırma) animasyonunun saniye cinsinden uzunluğu")]
    public float yellingDuration = 1.5f; 
    [Tooltip("Siluetin oyuncuya koşma hızı")]
    public float sprintSpeed = 10f; 

    public bool IsScaring { get; private set; } 

    public void ExecuteScare(Transform player)
    {
        if (IsScaring) return;
        StartCoroutine(ScareRoutine(player));
    }

    private IEnumerator ScareRoutine(Transform player)
    {
        IsScaring = true;

        PlayerController pController = player.GetComponent<PlayerController>(); 
        if (pController != null) pController.canMove = false; 

        // 1. EVRE: KİLİTLENME VE ÇIĞLIK
        transform.LookAt(new Vector3(player.position.x, transform.position.y, player.position.z));
        
        // // SİSİ KAPAT
        // ParticleSystem[] particles = GetComponentsInChildren<ParticleSystem>();
        // foreach(ParticleSystem p in particles) p.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        if (silhouetteAnimator != null) silhouetteAnimator.SetTrigger("Jumpscare"); 
        if (jumpscareAudio != null) jumpscareAudio.Play();
        if (scaryFaceModel != null && normalModel != null)
        {
            normalModel.SetActive(false);
            scaryFaceModel.SetActive(true);
        }

        // Animator'ın Yelling (Bağırma) animasyonunu bitirmesini bekle
        yield return new WaitForSeconds(yellingDuration);

        // 2. EVRE: DEPAR (SPRINT) - Dinamik Mesafe Kontrolü
        float distanceToPlayer = Vector3.Distance(transform.position, player.position);
        
        // Eğer oyuncu zaten dibimizde değilse (2 metreden uzaktaysa), üstüne koş
        if (distanceToPlayer > 2.0f)
        {
            while (Vector3.Distance(transform.position, player.position) > 1.2f)
            {
                // Lerp yerine MoveTowards kullanıyoruz ki "havalanma" yapmadan gerçekçi hızla koşsun
                transform.position = Vector3.MoveTowards(transform.position, 
                                     new Vector3(player.position.x, transform.position.y, player.position.z), 
                                     sprintSpeed * Time.deltaTime);
                
                // Koşarken her frame oyuncuya bakmaya devam et
                transform.LookAt(new Vector3(player.position.x, transform.position.y, player.position.z));
                yield return null;
            }
        }

        // 3. EVRE: YÜZE ÇARPMA (IMPACT) & KAMERA ŞOKU
        float originalFOV = mainCamera != null ? mainCamera.fieldOfView : 60f;
        if (mainCamera != null) mainCamera.fieldOfView = 35f; // Klostrofobik ani zoom

        // Şiddetli Kamera Sarsıntısı (Sadece 0.3 saniye sürer)
        float elapsedShake = 0f;
        Vector3 camOriginalPos = mainCamera.transform.localPosition;
        while (elapsedShake < 0.3f)
        {
            float shakeX = Random.Range(-0.1f, 0.1f);
            float shakeY = Random.Range(-0.1f, 0.1f);
            mainCamera.transform.localPosition = camOriginalPos + new Vector3(shakeX, shakeY, 0);
            elapsedShake += Time.deltaTime;
            yield return null;
        }
        mainCamera.transform.localPosition = camOriginalPos; // Kamerayı düzelt

        yield return new WaitForSeconds(0.2f); // Şoku algılaması için ufak bir es

        // 4. EVRE: TEMİZLİK VE SIFIRLAMA (Bugların Çözüldüğü Yer)
        if (mainCamera != null) mainCamera.fieldOfView = originalFOV;
        if (scaryFaceModel != null && normalModel != null)
        {
            normalModel.SetActive(true);
            scaryFaceModel.SetActive(false);
        }
        
        transform.position = new Vector3(0, -1000f, 0); 
        
        // KRİTİK DÜZELTME: Animator'ı zorla "idle" durumuna geri döndür.
        if (silhouetteAnimator != null)
        {
            silhouetteAnimator.ResetTrigger("Jumpscare");
            silhouetteAnimator.Play("idle", 0, 0f); // 0. saniyesinden itibaren idle'a geç
        }

        if (GameManager.Instance != null) GameManager.Instance.correctDecisionCount = 0;
        if (pController != null) pController.canMove = true; 

        IsScaring = false;
    }
}