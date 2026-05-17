using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement; // Para cargar escenas

public class GameManager : MonoBehaviour
{
    public int puntosActuales = 0;
    public int recordPuntos;
    public TextMeshProUGUI textoPuntos;
    public TextMeshProUGUI textoRecord;

    void Start()
    {
        // Recupera el record guardado
        recordPuntos = PlayerPrefs.GetInt("HighScore", 0);
        ActualizarInterfaz();
    }

    public void SumarPuntos(int cantidad)
    {
        puntosActuales += cantidad;

        if (puntosActuales > recordPuntos)
        {
            recordPuntos = puntosActuales;
            PlayerPrefs.SetInt("HighScore", recordPuntos);
        }
        ActualizarInterfaz();
    }

    void ActualizarInterfaz()
    {
        textoPuntos.text = "Puntos: " + puntosActuales;
        textoRecord.text = "Record: " + recordPuntos;
    }

    public void ReiniciarJuego()
    {
        // Carga la escena actual para crear el bucle
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
} 