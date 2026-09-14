using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;
using System.Collections;

public class MenuHoverEffect : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public TextMeshProUGUI buttonText;
    
    [Header("Animasyon Ayarları")]
    [Tooltip("Fare üzerine gelince harflerin ne kadar açılacağı")]
    public float hoverSpacing = 10f; 
    [Tooltip("Geçişin pürüzsüzlük hızı")]
    public float transitionSpeed = 12f;

    [Header("Renk Ayarları")]
    public Color normalColor = new Color(0.5f, 0.5f, 0.5f, 1f); // Soluk Gri
    public Color hoverColor = Color.white; // Bembeyaz Parıldama

    private float normalSpacing;
    private Coroutine hoverCoroutine;

    void Start()
    {
        // TextMeshPro referansı verilmediyse otomatik bul
        if (buttonText == null) buttonText = GetComponentInChildren<TextMeshProUGUI>();
        
        // Başlangıç değerlerini kaydet ve rengi soluk yap
        normalSpacing = buttonText.characterSpacing;
        buttonText.color = normalColor;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (hoverCoroutine != null) StopCoroutine(hoverCoroutine);
        hoverCoroutine = StartCoroutine(TransitionEffect(hoverSpacing, hoverColor));
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (hoverCoroutine != null) StopCoroutine(hoverCoroutine);
        hoverCoroutine = StartCoroutine(TransitionEffect(normalSpacing, normalColor));
    }

    private IEnumerator TransitionEffect(float targetSpacing, Color targetColor)
    {
        while (Mathf.Abs(buttonText.characterSpacing - targetSpacing) > 0.05f || 
               Vector4.Distance((Vector4)buttonText.color, (Vector4)targetColor) > 0.01f)
        {
            // Lerp ile saniyede 60 kare pürüzsüz geçiş (Fade & Expand)
            buttonText.characterSpacing = Mathf.Lerp(buttonText.characterSpacing, targetSpacing, Time.unscaledDeltaTime * transitionSpeed);
            buttonText.color = Color.Lerp(buttonText.color, targetColor, Time.unscaledDeltaTime * transitionSpeed);
            yield return null;
        }
        
        buttonText.characterSpacing = targetSpacing;
        buttonText.color = targetColor;
    }
}