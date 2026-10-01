using UnityEngine;

[RequireComponent(typeof(SilhouetteJumpscare))]
public class SilhouetteAI : MonoBehaviour
{
    [Header("Hedef ve Ayarlar")]
    public Transform player;
    public Camera playerCamera; 
    public float rotationSpeed = 3f;
    public float dangerDistance = 3.5f; 
    public float timeToScare = 2.0f; 

    private float proximityTimer = 0f;
    private SilhouetteJumpscare jumpscareTrigger;

    private void Awake()
    {
        jumpscareTrigger = GetComponent<SilhouetteJumpscare>();
    }

    // YENİ: Canan her sahneye çıktığında (her yeni rauntta) hafızasını ve süresini sıfırlar
    private void OnEnable()
    {
        proximityTimer = 0f;
    }

    private void Update()
    {
        // Eğer oyuncu yoksa veya Canan ŞU AN jumpscare yapıyorsa hiçbir şey yapma (olduğun yerde dur)
        if (player == null || jumpscareTrigger.IsScaring) return;

        Vector3 direction = player.position - transform.position;
        direction.y = 0; 
        if (direction != Vector3.zero)
        {
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(direction), Time.deltaTime * rotationSpeed);
        }

        if (Vector3.Distance(transform.position, player.position) <= dangerDistance)
        {
            proximityTimer += Time.deltaTime;
            if (proximityTimer >= timeToScare)
            {
                // KORKUTMA BAŞLIYOR: Bir sonraki raunt için süreyi anında sıfırla
                proximityTimer = 0f; 
                
                bool isLooking = IsPlayerLookingAtMe();
                jumpscareTrigger.ExecuteScare(player, isLooking); 
            }
        }
        else
        {
            proximityTimer = 0f;
        }
    }

    private bool IsPlayerLookingAtMe()
    {
        if (playerCamera == null) return true; 

        // Canan'ın göğüs/yüz hizasını (1.5 metre yukarısını) hedef alıyoruz
        Vector3 chestPosition = transform.position + Vector3.up * 1.5f; 
        
        Vector3 viewportPoint = playerCamera.WorldToViewportPoint(chestPosition);

        bool isCananOnScreen = viewportPoint.z > 0 && 
                               viewportPoint.x > -0.1f && viewportPoint.x < 1.1f && 
                               viewportPoint.y > -0.1f && viewportPoint.y < 1.1f;

        return isCananOnScreen; 
    }
}