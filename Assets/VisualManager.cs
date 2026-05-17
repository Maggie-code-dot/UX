using UnityEngine;

public class VisualManager : MonoBehaviour
{
    [Header("Referencias")]
    public Camera mainCamera;
    public GameObject objetoDelGatito;

    [Header("Configuración de Colores")]
    public Color colorDeFondo = Color.cyan;
    public Color colorDelGatito = Color.magenta;

    void Start()
    {
        AplicarCambiosVisuales();
    }

    public void AplicarCambiosVisuales()
    {
        
        if (mainCamera != null)
        {
            mainCamera.backgroundColor = colorDeFondo;
        }

        
        if (objetoDelGatito != null)
        {
            MeshRenderer gatoRenderer = objetoDelGatito.GetComponentInChildren<MeshRenderer>();

            if (gatoRenderer != null && gatoRenderer.sharedMaterial != null)
            {
                gatoRenderer.material.color = colorDelGatito;

                // Usar un nombre de propiedad estándar para evitar errores
                if (gatoRenderer.material.HasProperty("_EmissionColor"))
                {
                    gatoRenderer.material.SetColor("_EmissionColor", colorDelGatito);
                    gatoRenderer.material.EnableKeyword("_EMISSION");
                }
            }
        }
    }

    // Para ver cambios en el editor
    void OnValidate()
    {
        if (!Application.isPlaying)
        {
            AplicarCambiosVisuales();
        }
    }
}