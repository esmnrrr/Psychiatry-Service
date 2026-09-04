using UnityEngine;

public class EventAnomaly : AnomalyBase
{
    public GameObject trapTrigger; // İçinden geçince oyuncuyu kaydıracak görünmez kutu
    public AudioSource anomalySound; // Havalandırma veya mırıldanma sesi

    public override void ActivateAnomaly()
    {
        if(trapTrigger != null) trapTrigger.SetActive(true);
        if(anomalySound != null) anomalySound.Play();
    }
    public override void ResetAnomaly()
    {
        if(trapTrigger != null) trapTrigger.SetActive(false);
        if(anomalySound != null) anomalySound.Stop();
    }
}