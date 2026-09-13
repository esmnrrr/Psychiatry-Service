using UnityEngine;

[RequireComponent(typeof(SilhouetteJumpscare))]
public class SilhouetteManager : MonoBehaviour
{
    [Header("Konumlandırma")]
    public Transform player;
    public float baseDistance = 15f; 
    public float approachStep = 4f;  

    private int wrongCount = 0; 
    private int currentFatalMistake = 3; 
    
    private SilhouetteJumpscare jumpscareTrigger;

    private void Awake()
    {
        jumpscareTrigger = GetComponent<SilhouetteJumpscare>();
    }

    private void Start()
    {
        // Telsizi Dinle (Observer)
        if (GameManager.Instance != null)
            GameManager.Instance.OnWrongDecision += HandleWrongDecision;

        PlayAllParticles();
    }

    private void PlayAllParticles()
    {
        ParticleSystem[] particles = GetComponentsInChildren<ParticleSystem>();
        foreach(ParticleSystem p in particles)
        {
            p.Play(true);
        }
    }

    private void OnDestroy()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.OnWrongDecision -= HandleWrongDecision;
    }

    private void HandleWrongDecision()
    {
        wrongCount++;
        Debug.Log($"[Silüet] Hata: {wrongCount}/{currentFatalMistake}");
        
        // Hata limiti dolduysa direkt patlat
        if (wrongCount >= currentFatalMistake)
        {
            jumpscareTrigger.ExecuteScare(player);
        }
    }

    // LoopStateController bunu her sarı çizgide çağırır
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