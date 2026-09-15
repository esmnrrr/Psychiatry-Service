using System.Collections;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Toggle))]
public class AnimatedToggle : MonoBehaviour
{
    [Header("UI Objeleri")]
    public RectTransform handle;         // Kayan kare kutumuz
    public Image backgroundImage;        // Kızağın (Arkaplanın) kendisi

    [Header("Pozisyon Ayarları")]
    public float offPosX = -15f;
    public float onPosX = 15f;
    public float speed = 10f;

    [Header("Kutu (Handle) Renkleri")]
    public Color handleOffColor = new Color(0.3f, 0.3f, 0.3f); // OFF iken kutu
    public Color handleOnColor = new Color(0.1f, 0.1f, 0.1f);  // ON iken kutu (Koyu olsun ki odaklansın)

    [Header("Arkaplan (Background) Renkleri")]
    public Color bgOffColor = new Color(0.08f, 0.08f, 0.08f);  // OFF iken arkaplan (Zifiri karanlığa yakın)
    public Color bgOnColor = new Color(0.83f, 0.83f, 0.83f);   // ON iken arkaplan (Kirli beyaz / #D4D4D4)

    private Toggle toggle;
    private Image handleImage;
    private Coroutine moveCoroutine;

    void Awake()
    {
        toggle = GetComponent<Toggle>();
        handleImage = handle.GetComponent<Image>();
        
        toggle.onValueChanged.AddListener(OnToggleChanged);
        
        // Başlangıç durumunu anında set et
        Vector2 startPos = handle.anchoredPosition;
        handle.anchoredPosition = new Vector2(toggle.isOn ? onPosX : offPosX, startPos.y);
        handleImage.color = toggle.isOn ? handleOnColor : handleOffColor;
        
        if (backgroundImage != null)
            backgroundImage.color = toggle.isOn ? bgOnColor : bgOffColor;
    }

    void OnToggleChanged(bool isOn)
    {
        if (moveCoroutine != null) StopCoroutine(moveCoroutine);
        moveCoroutine = StartCoroutine(SlideHandle(isOn));
    }

    IEnumerator SlideHandle(bool isOn)
    {
        float targetX = isOn ? onPosX : offPosX;
        Color targetHandleColor = isOn ? handleOnColor : handleOffColor;
        Color targetBgColor = isOn ? bgOnColor : bgOffColor;
        
        Vector2 startPos = handle.anchoredPosition;
        Vector2 targetPos = new Vector2(targetX, startPos.y);
        Color startHandleColor = handleImage.color;
        Color startBgColor = backgroundImage != null ? backgroundImage.color : targetBgColor;

        float t = 0;
        while (t < 1f)
        {
            t += Time.deltaTime * speed;
            handle.anchoredPosition = Vector2.Lerp(startPos, targetPos, t);
            handleImage.color = Color.Lerp(startHandleColor, targetHandleColor, t);
            
            if (backgroundImage != null)
                backgroundImage.color = Color.Lerp(startBgColor, targetBgColor, t);
                
            yield return null;
        }
    }
}