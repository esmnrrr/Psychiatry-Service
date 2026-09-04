using UnityEngine;

public class TransformAnomaly : AnomalyBase
{
    public GameObject originalObject;
    public GameObject mutatedObject;

    public override void ActivateAnomaly()
    {
        originalObject.SetActive(false);
        mutatedObject.SetActive(true);
    }
    public override void ResetAnomaly()
    {
        originalObject.SetActive(true);
        mutatedObject.SetActive(false);
    }
}