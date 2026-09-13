using UnityEngine;

public class DisappearanceAnomaly : AnomalyBase
{
    public GameObject targetObject; // Kaybolacak obje
    public override void ActivateAnomaly() => targetObject.SetActive(false);
    public override void ResetAnomaly() => targetObject.SetActive(true);
}