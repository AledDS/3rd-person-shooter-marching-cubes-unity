using UnityEngine;


public class BalaMosquito : MonoBehaviour
{
    public float velocidad = 20f;
    public float tiempoVida = 5f;

    private GameObject meshGeneratorGO;
    private MeshGenerator meshGen;

    private Vector3 direccion;

    public void Inicializar(Vector3 dir)
    {
        direccion = dir.normalized;
        GameObject meshGeneratorGO = GameObject.Find("Mesh Generator");
        meshGen = meshGeneratorGO.GetComponent<MeshGenerator>();
        Destroy(gameObject, tiempoVida); // Destruir después de cierto tiempo
    }

    void Update()
    {
        transform.position += direccion * velocidad * Time.deltaTime;
    }

    void OnTriggerEnter(Collider other)
    {

        if (other.CompareTag("Shield"))
        {
            Debug.Log("Shield");
            direccion = Vector3.Reflect(direccion, Vector3.right);
        }
        else if (other.CompareTag("Enemy"))
        {
            Debug.Log("Enemy");
            other.GetComponent<Enemy>()?.TomarDaño(1);
        }

        // Aquí podés agregar daño, efectos, etc.
        if (other.CompareTag("Player"))
        {
            Destroy(gameObject); // Destruye la bala al impactar
            // Ejemplo: other.GetComponent<SaludJugador>()?.TomarDaño(daño);
        }

        if (other.CompareTag("Ground"))
        {
            meshGen.setPosClick(transform.position);
            Destroy(gameObject); // Destruye la bala al impactar
        }

      

        
    }
}

