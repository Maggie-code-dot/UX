using UnityEngine;
using System.Collections.Generic;

public class GeneradorNiveles : MonoBehaviour
{
    [Header("Configuración de Nivel")]
    public GameObject plataformaPrefab;
    public int nivelesIniciales = 10;
    public float distanciaEntreNiveles = 4.5f; 

    private float posicionYActual = 0f;
    private Transform playerTransform;
    private List<GameObject> nivelesActivos = new List<GameObject>();

    void Start()
    {
        playerTransform = GameObject.FindGameObjectWithTag("Player").transform;

        // Para generar el bloque inicial
        for (int i = 0; i < nivelesIniciales; i++)
        {
            GenerarPlataforma();
        }
    }

    void Update()
    {
        // Para el infinito
        if (playerTransform.position.y < posicionYActual + (nivelesIniciales * distanciaEntreNiveles))
        {
            GenerarPlataforma();
            EliminarNivelAntiguo();
        }
    }

    void GenerarPlataforma()
    {
        // Instancia la plataforma en la posición Y actual
        GameObject nuevaPlataforma = Instantiate(plataformaPrefab, new Vector3(0, posicionYActual, 0), Quaternion.identity);
        nuevaPlataforma.transform.parent = this.transform;

        // Curva de dificultad: Rotación aleatoria para que los huecos no se alineen
        nuevaPlataforma.transform.eulerAngles = new Vector3(0, Random.Range(0, 360), 0);

        nivelesActivos.Add(nuevaPlataforma);
        posicionYActual -= distanciaEntreNiveles; // Para bajar el siguiente nivel
    }

    void EliminarNivelAntiguo()
    {
        if (nivelesActivos.Count > nivelesIniciales + 5)
        {
            Destroy(nivelesActivos[0]);
            nivelesActivos.RemoveAt(0);
        }
    }
}
