using UnityEngine;

public class MaterialAnomaly : AnomalyBase
{
    [Header("Materyal Ayarları")]
    [Tooltip("Materyalleri değişecek olan obje")]
    public MeshRenderer targetRenderer; 
    
    [Tooltip("Anomali anında objeye giydirilecek olan YENİ materyallerin LİSTESİ")]
    public Material[] anomalyMaterials; 

    // Orijinal materyal LİSTESİNİ kod kendi kendine hafızada tutacak
    private Material[] originalMaterials; 

    private void Awake()
    {
        if (targetRenderer != null)
        {
            // Objenin üzerindeki TÜM orijinal materyalleri (0-Opak, 1-Cam vs.) hafızaya al
            originalMaterials = targetRenderer.sharedMaterials;
        }
    }

    public override void ActivateAnomaly()
    {
        // Anomali zarı tuttuğunda tüm materyal listesini değiştir
        if (targetRenderer != null && anomalyMaterials != null && anomalyMaterials.Length > 0)
        {
            targetRenderer.sharedMaterials = anomalyMaterials;
        }
    }

    public override void ResetAnomaly()
    {
        // Tur bittiğinde tertemiz orijinal materyal listesine geri dön
        if (targetRenderer != null && originalMaterials != null && originalMaterials.Length > 0)
        {
            targetRenderer.sharedMaterials = originalMaterials;
        }
    }
}