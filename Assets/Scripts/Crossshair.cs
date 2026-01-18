using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Sistema de mira simple con diferentes estilos
/// </summary>
public class Crosshair : MonoBehaviour
{
    [Header("Configuración de Mira")]
    [Tooltip("Tipo de mira a usar")]
    public CrosshairType Type = CrosshairType.SimpleImage;
    
    [Header("Mira de Imagen (UI)")]
    [Tooltip("Imagen de la mira (opcional)")]
    public Image CrosshairImage;
    
    [Tooltip("Color de la mira")]
    public Color CrosshairColor = Color.white;
    
    [Tooltip("Tamaño de la mira")]
    public float CrosshairSize = 20f;
    
    [Header("Mira Dinámica")]
    [Tooltip("¿La mira se expande al disparar?")]
    public bool DynamicCrosshair = false;
    
    [Tooltip("Tamaño cuando se expande")]
    public float ExpandedSize = 35f;
    
    [Tooltip("Velocidad de retorno al tamaño normal")]
    public float ReturnSpeed = 5f;
    
    [Header("Mira 3D (Mundo)")]
    [Tooltip("GameObject de la mira 3D")]
    public GameObject CrosshairMarker3D;
    
    [Tooltip("Distancia máxima del raycast")]
    public float MaxDistance = 100f;
    
    [Tooltip("Capas a detectar")]
    public LayerMask HitLayers = -1;
    
    [Tooltip("Color cuando apunta a enemigo")]
    public Color EnemyColor = Color.red;
    
    [Tooltip("Color normal")]
    public Color NormalColor = Color.white;
    
    private float currentSize;
    private Vector3 originalScale;
    private Camera mainCamera;
    
    public enum CrosshairType
    {
        SimpleImage,      // Imagen fija en el centro
        Dynamic,          // Se expande al disparar
        WorldSpace3D,     // Marca 3D en el mundo
        RaycastDot        // Punto que sigue al raycast
    }

    void Start()
    {
        mainCamera = Camera.main;
        currentSize = CrosshairSize;
        
        if (CrosshairImage != null)
        {
            originalScale = CrosshairImage.rectTransform.localScale;
            CrosshairImage.color = CrosshairColor;
        }
        
        SetupCrosshair();
    }

    void Update()
    {
        switch (Type)
        {
            case CrosshairType.SimpleImage:
                UpdateSimpleCrosshair();
                break;
                
            case CrosshairType.Dynamic:
                UpdateDynamicCrosshair();
                break;
                
            case CrosshairType.WorldSpace3D:
                UpdateWorldSpaceCrosshair();
                break;
                
            case CrosshairType.RaycastDot:
                UpdateRaycastCrosshair();
                break;
        }
    }

    private void SetupCrosshair()
    {
        // Si no hay imagen asignada, crear una simple
        if (CrosshairImage == null && (Type == CrosshairType.SimpleImage || Type == CrosshairType.Dynamic))
        {
            CreateSimpleCrosshair();
        }
        
        // Configurar mira 3D si es necesario
        if (Type == CrosshairType.WorldSpace3D && CrosshairMarker3D == null)
        {
            CreateWorldSpaceCrosshair();
        }
    }

    private void CreateSimpleCrosshair()
    {
        // Crear Canvas si no existe
        Canvas canvas = FindObjectOfType<Canvas>();
        if (canvas == null)
        {
            GameObject canvasObj = new GameObject("CrosshairCanvas");
            canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasObj.AddComponent<UnityEngine.UI.CanvasScaler>();
            canvasObj.AddComponent<UnityEngine.UI.GraphicRaycaster>();
        }

        // Crear imagen de mira
        GameObject crosshairObj = new GameObject("Crosshair");
        crosshairObj.transform.SetParent(canvas.transform, false);
        
        CrosshairImage = crosshairObj.AddComponent<Image>();
        CrosshairImage.color = CrosshairColor;
        
        RectTransform rect = CrosshairImage.rectTransform;
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = new Vector2(CrosshairSize, CrosshairSize);
        rect.anchoredPosition = Vector2.zero;
        
        // Crear sprite simple de cruz
        Texture2D tex = CreateCrossTexture();
        CrosshairImage.sprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f));
        
        originalScale = rect.localScale;
    }

    private void CreateWorldSpaceCrosshair()
    {
        CrosshairMarker3D = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        CrosshairMarker3D.name = "CrosshairMarker3D";
        CrosshairMarker3D.transform.localScale = Vector3.one * 0.1f;
        
        // Hacer que ignore colisiones
        Destroy(CrosshairMarker3D.GetComponent<Collider>());
        
        // Color emisivo
        var renderer = CrosshairMarker3D.GetComponent<Renderer>();
        renderer.material = new Material(Shader.Find("Standard"));
        renderer.material.EnableKeyword("_EMISSION");
        renderer.material.SetColor("_EmissionColor", NormalColor);
    }

    private Texture2D CreateCrossTexture()
    {
        int size = 32;
        Texture2D tex = new Texture2D(size, size);
        Color[] pixels = new Color[size * size];
        
        // Crear cruz simple
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                // Líneas vertical y horizontal
                if ((x >= size/2 - 1 && x <= size/2 + 1) || (y >= size/2 - 1 && y <= size/2 + 1))
                {
                    // No dibujar el centro
                    if (!(x >= size/2 - 2 && x <= size/2 + 2 && y >= size/2 - 2 && y <= size/2 + 2))
                    {
                        pixels[y * size + x] = Color.white;
                    }
                    else
                    {
                        pixels[y * size + x] = Color.clear;
                    }
                }
                else
                {
                    pixels[y * size + x] = Color.clear;
                }
            }
        }
        
        tex.SetPixels(pixels);
        tex.Apply();
        return tex;
    }

    private void UpdateSimpleCrosshair()
    {
        if (CrosshairImage != null)
        {
            CrosshairImage.rectTransform.sizeDelta = new Vector2(currentSize, currentSize);
        }
    }

    private void UpdateDynamicCrosshair()
    {
        // Volver gradualmente al tamaño original
        if (currentSize > CrosshairSize)
        {
            currentSize = Mathf.Lerp(currentSize, CrosshairSize, Time.deltaTime * ReturnSpeed);
        }
        
        if (CrosshairImage != null)
        {
            CrosshairImage.rectTransform.sizeDelta = new Vector2(currentSize, currentSize);
        }
    }

    private void UpdateWorldSpaceCrosshair()
    {
        if (CrosshairMarker3D == null || mainCamera == null)
            return;

        Ray ray = new Ray(mainCamera.transform.position, mainCamera.transform.forward);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, MaxDistance, HitLayers))
        {
            CrosshairMarker3D.SetActive(true);
            CrosshairMarker3D.transform.position = hit.point + hit.normal * 0.01f;
            
            // Cambiar color si apunta a enemigo
            if (hit.collider.CompareTag("Enemy"))
            {
                var renderer = CrosshairMarker3D.GetComponent<Renderer>();
                renderer.material.SetColor("_EmissionColor", EnemyColor);
                if (CrosshairImage != null)
                    CrosshairImage.color = EnemyColor;
            }
            else
            {
                var renderer = CrosshairMarker3D.GetComponent<Renderer>();
                renderer.material.SetColor("_EmissionColor", NormalColor);
                if (CrosshairImage != null)
                    CrosshairImage.color = NormalColor;
            }
        }
        else
        {
            CrosshairMarker3D.SetActive(false);
        }
    }

    private void UpdateRaycastCrosshair()
    {
        // Similar a WorldSpace pero solo mueve la UI
        if (mainCamera == null)
            return;

        Ray ray = new Ray(mainCamera.transform.position, mainCamera.transform.forward);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, MaxDistance, HitLayers))
        {
            // Cambiar color si apunta a enemigo
            if (hit.collider.CompareTag("Enemy"))
            {
                if (CrosshairImage != null)
                    CrosshairImage.color = EnemyColor;
            }
            else
            {
                if (CrosshairImage != null)
                    CrosshairImage.color = NormalColor;
            }
        }
    }

    // Método público para expandir la mira (llamar al disparar)
    public void ExpandCrosshair()
    {
        if (DynamicCrosshair)
        {
            currentSize = ExpandedSize;
        }
    }

    // Dibujar gizmos para debugging
    void OnDrawGizmos()
    {
        if (mainCamera == null)
            mainCamera = Camera.main;
            
        if (mainCamera != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawRay(mainCamera.transform.position, mainCamera.transform.forward * MaxDistance);
        }
    }
}