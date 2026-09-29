using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class DemoManager : MonoBehaviour
{
    [Header("UI Ayarları")]
    [Tooltip("İçinde siyah panel ve yazıların olduğu Canvas Group")]
    public CanvasGroup demoEndUI; 
    public float kararmaSuresi = 2f; // Ekranın siyaha düşme hızı

    public void DemoyuBitir()
    {
        StartCoroutine(BitisSekansi());
    }

    private IEnumerator BitisSekansi()
    {
        // 1. Oyuncunun hareketini ve kamerasını dondur
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            PlayerController pc = player.GetComponent<PlayerController>();
            if (pc != null) pc.canMove = false;
        }

        // 2. Ekranı yavaşça karart
        demoEndUI.gameObject.SetActive(true);
        float timer = 0f;
        while (timer < kararmaSuresi)
        {
            demoEndUI.alpha = Mathf.Lerp(0, 1, timer / kararmaSuresi);
            timer += Time.deltaTime;
            yield return null;
        }
        demoEndUI.alpha = 1f;

        // 3. Fare imlecini oyuncuya geri ver ki butona tıklayabilsin
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    // Bu fonksiyonu "Ana Menüye Dön" butonunun OnClick() kısmına bağlayacağız
    public void AnaMenuyeDon()
    {
        // "MainMenu" yerine kendi ana menü sahnenin tam adını yaz
        SceneManager.LoadScene("MainMenu"); 
    }
}