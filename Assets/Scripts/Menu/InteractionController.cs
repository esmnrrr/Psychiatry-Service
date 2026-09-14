using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class InteractionController : MonoBehaviour
{
    [Header("UI Referansları")]
    public RectTransform crosshair;
    public TextMeshProUGUI interactText;

    [Header("Etkileşim Ayarları")]
    public float interactDistance = 3f; // Ne kadar uzaktan etkileşime girilebilir
    public LayerMask interactableLayer; // Sadece bu katmandaki objelere tepki ver

    // Animasyon hedefleri
    private Vector3 normalScale = new Vector3(1f, 1f, 1f);
    private Vector3 activeScale = new Vector3(2.5f, 2.5f, 2.5f); // Nokta büyüyüp çembere dönüşsün
    private float targetAlpha = 0f;
    private Vector3 targetScale;

    void Start()
    {
        targetScale = normalScale;
    }

    void Update()
    {
        RaycastHit hit;
        // Kameranın tam ortasından ileriye doğru görünmez bir ışın (Raycast) at
        if (Physics.Raycast(Camera.main.transform.position, Camera.main.transform.forward, out hit, interactDistance, interactableLayer))
        {
            // Noktayı büyüt ve yazıyı göster
            targetScale = activeScale;
            targetAlpha = 1f; 
            
            // OYUNCU E'YE BASARSA ETKİLEŞİME GİR (Senin eski kodundan)
            if (Input.GetKeyDown(KeyCode.E))
            {
                hit.collider.GetComponent<InteractableObject>()?.Interact();
            }
        }
        else
        {
            // Oyuncu başka yere bakıyorsa eski haline dön:
            targetScale = normalScale;
            targetAlpha = 0f; // Yazıyı gizle (Fade-out)
        }

        // Lerp kullanarak değerleri yumuşakça (animasyonlu) değiştir
        crosshair.localScale = Vector3.Lerp(crosshair.localScale, targetScale, Time.deltaTime * 8f);
        
        Color textColor = interactText.color;
        textColor.a = Mathf.Lerp(textColor.a, targetAlpha, Time.deltaTime * 8f);
        interactText.color = textColor;
    }
}