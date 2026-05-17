using System.Collections;
using UnityEngine;

public class SuperVelocidadGato : MonoBehaviour
{
    [Header("Configuración de Velocidad")]
    public float velocidadNormal = 5f;
    public float superVelocidad = 12f;
    private float velocidadActual;

    [Header("Efectos Visuales")]
    public TrailRenderer estelaGato; // Arrastra aquí el componente Trail Renderer
    public float duracionEfecto = 2.5f; // No debe durar más de 3 segundos según la rúbrica

    private bool estaEnSuperVelocidad = false;

    void Start()
    {
        velocidadActual = velocidadNormal;
        if (estelaGato != null)
        {
            estelaGato.enabled = false; // Aseguramos que empiece apagada
        }
    }

    // PUESTO AQUÍ: Detecta si presionas la barra espaciadora para activar el efecto rápido
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            ActivarModoFrenesi();
        }
    }

    // Este método lo puedes llamar cuando ocurra el evento (ej. pasar 3 niveles seguidos)
    public void ActivarModoFrenesi()
    {
        if (!estaEnSuperVelocidad)
        {
            StartCoroutine(CorutinaSuperVelocidad());
        }
    }

    IEnumerator CorutinaSuperVelocidad()
    {
        estaEnSuperVelocidad = true;
        velocidadActual = superVelocidad; // Cambia la velocidad de traslación

        if (estelaGato != null)
        {
            estelaGato.enabled = true; // Activa la estela
        }

        // Espera el tiempo configurado (menor a 3 segundos)
        yield return new WaitForSeconds(duracionEfecto);

        // Restaurar estado normal
        velocidadActual = velocidadNormal;
        if (estelaGato != null)
        {
            estelaGato.enabled = false; // Apaga la estela
        }
        estaEnSuperVelocidad = false;
    }
}