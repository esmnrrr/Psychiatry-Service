using UnityEngine;
using System.Collections;

public class SilhouetteManager : MonoBehaviour
{
    [Header("Ayarlar")]
    public Transform player;
    public float baseDistance = 15f; 
    public float approachStep = 4f;  

    [Header("Jump Scare Ekranı")]
    public GameObject jumpScareImage; 

    private int wrongCount = 0; 
    private int currentFatalMistake = 3; 

    private void Start()
    {
        // Gözlemci (Observer) Pattern
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnWrongDecision += HandleWrongDecision;
        }

        PlayAllParticles();
    }

    private void OnDestroy()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnWrongDecision -= HandleWrongDecision;
        }
    }

    // LoopStateController her Stage Prep (Sarı Çizgi) aşamasında bunu çağırır
    public void RepositionBehindPlayer(Transform startPoint)
    {
        float currentDistance = Mathf.Max(baseDistance - (wrongCount * approachStep), 2f);

        Vector3 flatForward = startPoint.forward;
        flatForward.y = 0; 
        flatForward.Normalize();
        
        Vector3 spawnPos = startPoint.position + (flatForward * currentDistance);
        spawnPos.y = startPoint.position.y; 

        transform.position = spawnPos;

        Vector3 lookPos = player.position;
        lookPos.y = transform.position.y; 
        transform.LookAt(lookPos);

        ResetAndPlayParticles();

        if (wrongCount >= currentFatalMistake)
        {
            StartCoroutine(JumpScareRoutine());
        }
    }

    private void HandleWrongDecision()
    {
        wrongCount++;
        Debug.Log("[SilhouetteManager] Silüet yaklaşıyor! Hata sayısı: " + wrongCount + "/" + currentFatalMistake);
    }

    private IEnumerator JumpScareRoutine()
    {
        PlayerController pController = player.GetComponent<PlayerController>(); 
        
        if (pController != null) pController.canMove = false; 

        // 1. ÜZERİNE KAYMA AŞAMASI
        float elapsed = 0f;
        float duration = 0.8f; 
        Vector3 startPos = transform.position;

        while (elapsed < duration)
        {
            float t = elapsed / duration;
            float shakeX = Random.Range(-0.05f, 0.05f);
            float floatY = Mathf.Sin(elapsed * 30f) * 0.1f; 

            Vector3 targetPlayerPos = player.position;
            targetPlayerPos.y = startPos.y; 

            Vector3 targetPos = Vector3.Lerp(startPos, targetPlayerPos, t);
            transform.position = targetPos + new Vector3(shakeX, floatY, 0);
            
            Vector3 lookPos = player.position;
            lookPos.y = transform.position.y;
            transform.LookAt(lookPos);

            elapsed += Time.deltaTime;
            yield return null; 
        }

        // 2. JUMP SCARE ANI
        if (jumpScareImage != null) jumpScareImage.SetActive(true);
        yield return new WaitForSeconds(1f); 
        
        // 3. SIFIRLAMA VE TEMİZLİK
        if (jumpScareImage != null) jumpScareImage.SetActive(false); 
        
        // Sadece sayacı sıfırlıyoruz. Oyuncu yürümeye devam edip Sarı Çizgiye basınca döngü kusursuzca devam edecek.
        wrongCount = 0; 
        if (GameManager.Instance != null) GameManager.Instance.correctDecisionCount = 0;

        transform.position = new Vector3(0, -1000f, 0); 

        if (pController != null) pController.canMove = true;
    }

    public void ResetMistakes()
    {
        wrongCount = 0;
        currentFatalMistake = Random.Range(2, 5);
    }

    private void PlayAllParticles()
    {
        ParticleSystem[] particles = GetComponentsInChildren<ParticleSystem>();
        foreach(ParticleSystem p in particles)
        {
            p.Play(true);
        }
    }

    private void ResetAndPlayParticles()
    {
        ParticleSystem[] particles = GetComponentsInChildren<ParticleSystem>();
        foreach(ParticleSystem p in particles)
        {
            p.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            p.Play(true);
        }
    }
}