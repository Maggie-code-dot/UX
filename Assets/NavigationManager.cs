using UnityEngine;
using UnityEngine.SceneManagement;

public class NavigationManager : MonoBehaviour
{
    public GameObject MenuPrincipal;
    public GameObject MenuFinJuego;
    public GameObject HUD;

    // Para cargar el nivel de juego 
    public void PlayGame()
    {
        SceneManager.LoadScene("SampleScene");
    }

    // Esta es la función que arregla que no se encimen los botones
    public void IniciarJuego()
    {
        if (MenuPrincipal != null) MenuPrincipal.SetActive(false);
        if (MenuFinJuego != null) MenuFinJuego.SetActive(false);
        if (HUD != null) HUD.SetActive(true);
    }

    // Para regresar al menú principal
    public void GoToMainMenu()
    {
        
        SceneManager.LoadScene("Menu");
    }

    // Para reiniciar el nivel actual
    public void RestartLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}