using UnityEngine;

public class TransportTrigger : MonoBehaviour
{
    [Tooltip("Işınlanılacak hedef nokta (Start Point veya Backward Point)")]
    public Transform targetDestination;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            CharacterController cc = other.GetComponent<CharacterController>();
            if (cc != null)
            {
                // Vektör Kilidi: Geri geri yürüyerek zarın içinden çıkmaya çalışırsa ışınlama!
                if (Vector3.Dot(cc.velocity.normalized, transform.forward) <= 0.1f) return;

                // Kusursuz Bağıl Işınlanma (Sıfır Titreme)
                Vector3 relativePosition = transform.InverseTransformPoint(other.transform.position);
                Quaternion relativeRotation = targetDestination.rotation * Quaternion.Inverse(transform.rotation);

                cc.enabled = false;
                other.transform.position = targetDestination.TransformPoint(relativePosition);
                other.transform.rotation = relativeRotation * other.transform.rotation;
                Physics.SyncTransforms();
                cc.enabled = true;

                // Işınlanma bittiğinde telsizden haber ver (kilitleri açsın)
                GameEvents.OnPlayerTeleported?.Invoke();
            }
        }
    }
}