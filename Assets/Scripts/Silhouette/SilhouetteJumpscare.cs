using UnityEngine;
using System.Collections;

public class SilhouetteJumpscare : MonoBehaviour
{
    [Header("Animasyon ve Görsel")]
    public Animator silhouetteAnimator;
    public GameObject normalModel;

    [Header("Efektler ve Kamera")]
    public AudioSource jumpscareAudio;
    public Camera mainCamera;
    public CanvasGroup blackoutCanvas;
    
    [Header("Zamanlama Ayarları")]
    public float yellingDuration = 1.5f; 
    public float sprintSpeed = 10f; 
    public float riseScreamDelay = 1.0f;

    public bool IsScaring { get; private set; } 

    public void ExecuteScare(Transform player)
    {
        ExecuteScare(player, true); // Eğer dışarıdan bakış açısı gönderilmemişse varsayılan olarak normal kovalama çalışsın
    }

    public void ExecuteScare(Transform player, bool isLookingAtCanan)
    {
        if (IsScaring) return;
        
        if (isLookingAtCanan)
            StartCoroutine(SprintScareRoutine(player)); // Eski, normal koşan jumpscare
        else
            StartCoroutine(RiseFromBelowScareRoutine(player)); // YENİ: Aşağıdan çıkan jumpscare
    }

    private IEnumerator RiseFromBelowScareRoutine(Transform player)
    {
        IsScaring = true;
        PlayerController pController = player.GetComponent<PlayerController>(); 
        if (pController != null) pController.canMove = false;

        // 1. IŞINLANMA: Canan'ı kameranın hemen önüne ve diz hizasına ışınla
        // Kamera hizasından kameranın baktığı yöne doğru 0.35 birim ileri, 1.2 birim aşağı
        Vector3 targetPos = mainCamera.transform.position + (mainCamera.transform.forward * 0.35f);
        targetPos.y = player.position.y; 
        transform.position = targetPos;
        
        // Yüzünü doğrudan kameraya dön
        Vector3 lookPos = mainCamera.transform.position;
        lookPos.y = transform.position.y; 
        transform.LookAt(lookPos);

        // 2. ANİMASYON: Eğilmiş halden ayağa kalkma animasyonunu tetikle
        if (silhouetteAnimator != null) silhouetteAnimator.SetTrigger("RiseScare");

        // Animasyonun yüz hizasına gelmesi için kısa bir süre bekle
        yield return new WaitForSeconds(riseScreamDelay);

        // 3. ÇIĞLIK VE TİTREME (IMPACT)
        if (jumpscareAudio != null)
        {
            jumpscareAudio.gameObject.SetActive(true); 
            jumpscareAudio.Play(); 
        }

        // Şiddetli Kamera Sarsıntısı (0.3 sn)
        float elapsedShake = 0f;
        Vector3 camOriginalPos = mainCamera.transform.localPosition;
        while (elapsedShake < 0.3f)
        {
            float shakeX = Random.Range(-0.15f, 0.15f);
            float shakeY = Random.Range(-0.15f, 0.15f);
            mainCamera.transform.localPosition = camOriginalPos + new Vector3(shakeX, shakeY, 0);
            elapsedShake += Time.deltaTime;
            yield return null;
        }
        mainCamera.transform.localPosition = camOriginalPos; 

        // 4. KARARTMA (BLACKOUT)
        // Işık patlama efektiyle aynı anda ekranı anında simsiyah yap
        if (blackoutCanvas != null) blackoutCanvas.alpha = 1f;

        // 1.5 saniye zifiri karanlıkta bekle
        yield return new WaitForSeconds(1.5f);

        // 5. TEMİZLİK VE SIFIRLAMA
        transform.position = new Vector3(0, -1000f, 0); 
        
        if (silhouetteAnimator != null)
        {
            silhouetteAnimator.ResetTrigger("RiseScare");
            silhouetteAnimator.Play("idle", 0, 0f); 
        }

        if (blackoutCanvas != null) blackoutCanvas.alpha = 0f; // Işıkları geri getir
        if (GameManager.Instance != null) GameManager.Instance.correctDecisionCount = 0;
        if (pController != null) pController.canMove = true; 

        IsScaring = false;
    }

    private IEnumerator SprintScareRoutine(Transform player)
    {
        IsScaring = true;

        PlayerController pController = player.GetComponent<PlayerController>(); 
        if (pController != null) pController.canMove = false; 

        // 1. EVRE: KİLİTLENME VE ÇIĞLIK
        transform.LookAt(new Vector3(player.position.x, transform.position.y, player.position.z));

        if (silhouetteAnimator != null) silhouetteAnimator.SetTrigger("Jumpscare"); 
        
        // --- KRİTİK ÇÖZÜM BURADA ---
        if (jumpscareAudio != null) 
        {
            // Önce sesin içinde bulunduğu o alt objeyi (ses tuzağını) zorla aktif et!
            jumpscareAudio.gameObject.SetActive(true); 
            
            // Şimdi güvenle çal
            jumpscareAudio.Play(); 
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
        transform.position = new Vector3(0, -1000f, 0); 
        
        // Animator'ı zorla "idle" durumuna geri döndür.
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