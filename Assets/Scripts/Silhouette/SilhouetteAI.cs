using UnityEngine;

[RequireComponent(typeof(SilhouetteJumpscare))]
public class SilhouetteAI : MonoBehaviour
{
    [Header("Hedef ve Ayarlar")]
    public Transform player;
    public float rotationSpeed = 3f;
    public float dangerDistance = 3.5f; 
    public float timeToScare = 2.0f; 

    private float proximityTimer = 0f;
    private SilhouetteJumpscare jumpscareTrigger;

    private void Awake()
    {
        // Jumpscare scriptini otomatik bulup tanımlar
        jumpscareTrigger = GetComponent<SilhouetteJumpscare>();
    }

    private void Update()
    {
        // Jumpscare anında veya oyuncu yoksa izlemeyi bırak
        if (player == null || jumpscareTrigger.IsScaring) return;

        // 1. Takip (LookAt) Matematiği
        Vector3 direction = player.position - transform.position;
        direction.y = 0; 
        if (direction != Vector3.zero)
        {
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(direction), Time.deltaTime * rotationSpeed);
        }

        // 2. Yakınlık ve Süre Ölçümü
        if (Vector3.Distance(transform.position, player.position) <= dangerDistance)
        {
            proximityTimer += Time.deltaTime;
            if (proximityTimer >= timeToScare)
            {
                proximityTimer = 0f;
                jumpscareTrigger.ExecuteScare(player); // 2 Saniye doldu, vur!
            }
        }
        else
        {
            proximityTimer = 0f;
        }
    }
}