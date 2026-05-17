using UnityEngine;

public class ControlGatito : MonoBehaviour
{
    public float fuerzaSalto = 6f;
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void OnCollisionEnter(Collision collision)
    {
        // Solo rebota y suma puntos si toca el Suelo
        if (collision.gameObject.CompareTag("Suelo") || collision.gameObject.name == "Cube")
        {
            // Aplica el salto constante
            rb.linearVelocity = new Vector3(0, fuerzaSalto, 0);

            // Busca el GameManager y suma puntos
            GameManager gm = FindFirstObjectByType<GameManager>();
            if (gm != null)
            {
                gm.SumarPuntos(10);
            }
        }
    }
}