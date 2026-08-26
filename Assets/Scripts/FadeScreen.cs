using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class FadeScreen : MonoBehaviour
{
    public Image blackScreenImage; // Ekrani kaplayan siyah UI Image

    public IEnumerator FadeOut(float duration) // Ekranı karart
    {
        float time = 0;
        Color color = blackScreenImage.color;
        
        while (time < duration)
        {
            time += Time.deltaTime;
            color.a = Mathf.Lerp(0, 1, time / duration);
            blackScreenImage.color = color;
            yield return null;
        }
    }

    public IEnumerator FadeIn(float duration) // Ekranı aydınlat
    {
        float time = 0;
        Color color = blackScreenImage.color;
        
        while (time < duration)
        {
            time += Time.deltaTime;
            color.a = Mathf.Lerp(1, 0, time / duration);
            blackScreenImage.color = color;
            yield return null;
        }
    }
}