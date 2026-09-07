using UnityEngine;

public class AppearanceAnomaly : AnomalyBase
{
    [Tooltip("Anomali anında GÖRÜNÜR olacak obje")]
    public GameObject targetObject;

    public override void ActivateAnomaly()
    {
        if (targetObject != null) targetObject.SetActive(true);
    }

    public override void ResetAnomaly()
    {
        if (targetObject != null) targetObject.SetActive(false);
    }
}