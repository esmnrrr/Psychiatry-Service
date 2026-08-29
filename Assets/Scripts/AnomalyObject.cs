using UnityEngine;

public class AnomalyObject : MonoBehaviour
{
    [Header("Gizlenecek Normal Obje")]
    [SerializeField] private GameObject normalObject;

    // Bu anomali objesi sahnede GÖRÜNÜR yapıldığında otomatik çalışır:
    private void OnEnable()
    {
        if (normalObject != null) normalObject.SetActive(false); // Normali sakla
    }

    // Bu anomali objesi sahnede GİZLENDİĞİNDE otomatik çalışır:
    private void OnDisable()
    {
        if (normalObject != null) normalObject.SetActive(true); // Normali geri getir
    }
}