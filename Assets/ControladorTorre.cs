using UnityEngine;

public class ControladorTorre : MonoBehaviour
{
    public float velocidadTeclado = 100f;

    void Update()
    {
        // Movimiento con flechas o A/D
        float giro = Input.GetAxis("Horizontal");

        if (giro != 0)
        {
            transform.Rotate(0, -giro * velocidadTeclado * Time.deltaTime, 0);
        }

        // Mantenemos lo del mouse por si acaso
        if (Input.GetMouseButton(0))
        {
            float mouseX = Input.GetAxis("Mouse X");
            transform.Rotate(0, -mouseX * 15f, 0);
        }
    }
}