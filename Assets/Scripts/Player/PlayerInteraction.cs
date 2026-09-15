using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{
    [Header("Ayarlar")]
    public Transform playerCamera;
    public float interactionDistance = 3f;
    public float fadeSpeed = 10f; 

    [Header("UI (Canvas Group) Referansları")]
    public CanvasGroup crosshairGroup;
    public CanvasGroup textGroup; 

    // Sistemin içindeyken çalışması için gizli kontrolör
    private bool isInsideTriggerZone = false; 

    private float targetCrosshairAlpha = 0f;
    private float targetTextAlpha = 0f;
    private InteractableObject currentInteractable;

    void Start()
    {
        if (crosshairGroup != null) crosshairGroup.alpha = 0f;
        if (textGroup != null) textGroup.alpha = 0f;
    }

    void Update()
    {
        targetCrosshairAlpha = 0f;
        targetTextAlpha = 0f;
        currentInteractable = null;

        // 1. AŞAMA: BoxCollider'ın (Tetikleyici) içinde miyiz?
        if (isInsideTriggerZone)
        {
            // İçerdeysek sadece Noktayı (Crosshair) göster
            targetCrosshairAlpha = 1f;

            // 2. AŞAMA: İçerdeyken kapıya (Interactable nesneye) bakıyor muyuz?
            RaycastHit hit;
            if (Physics.Raycast(playerCamera.position, playerCamera.forward, out hit, interactionDistance))
            {
                if (hit.collider.CompareTag("Interactable"))
                {
                    // Kapıya bakıyoruz! [E] yazısını da göster
                    targetTextAlpha = 1f;
                    currentInteractable = hit.collider.GetComponent<InteractableObject>();

                    if (Input.GetKeyDown(KeyCode.E) && currentInteractable != null)
                    {
                        currentInteractable.Interact();
                    }
                }
            }
        }

        // Renkleri pürüzsüzce (Fade) uygula
        if (crosshairGroup != null)
            crosshairGroup.alpha = Mathf.Lerp(crosshairGroup.alpha, targetCrosshairAlpha, Time.deltaTime * fadeSpeed);

        if (textGroup != null)
            textGroup.alpha = Mathf.Lerp(textGroup.alpha, targetTextAlpha, Time.deltaTime * fadeSpeed);
    }

    // --- SENİN İSTEDİĞİN BOX COLLIDER (TRIGGER) KONTROLLERİ ---

    private void OnTriggerEnter(Collider other)
    {
        // Karakterimiz kapının etrafındaki BoxCollider'a GİRDİĞİNDE
        if (other.CompareTag("Interactable"))
        {
            isInsideTriggerZone = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        // Karakterimiz kapının etrafındaki BoxCollider'dan ÇIKTIĞINDA
        if (other.CompareTag("Interactable"))
        {
            isInsideTriggerZone = false;
        }
    }
}