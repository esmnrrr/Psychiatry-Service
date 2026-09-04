using UnityEngine;
using UnityEngine.Events;

public class TriggerEvent : MonoBehaviour
{
    [Header("Oyuncu Kutunun İçine Girince Ne Olsun?")]
    public UnityEvent onPlayerEnter;

    private void OnTriggerEnter(Collider other)
    {
        //Atmosfer ve Kozmetik (Jumpscare) olayları
        //Oyuncu ana koridorda yürürken görünmez bir kutuya (TriggerEvent) çarpsın.
        //Inspector'dan bu UnityEvent'in içine bir ses dosyasını (fısıltı) veya patlayan bir ampulü sürükle.
        //Oyuncu oradan geçince fısıltı çalsın.
        //Oyunu bozmayacak, skoru etkilemeyecek, sadece oyuncuyu korkutacak o anlık atmosfer olayları
    }
}