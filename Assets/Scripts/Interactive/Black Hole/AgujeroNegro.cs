using UnityEngine;

public class AgujeroNegroBala : MonoBehaviour
{
    public float velocidad = 20f;
    public float tiempoVida = 5f;
    public float radioAtraccion = 10f;
    public float fuerza = 50f;
    public float duracionAtraccion = 2f;
    public LayerMask capasAfectadas;

    private GameObject meshGeneratorGO;
    private MeshGenerator meshGen;

    private Vector3 direccion;

    public void Inicializar(Vector3 dir)
    {
        direccion = dir.normalized;
        GameObject meshGeneratorGO = GameObject.Find("Mesh Generator");
        meshGen = meshGeneratorGO.GetComponent<MeshGenerator>();
        Destroy(gameObject, tiempoVida); // destruir tras tiempo máximo si no choca
    }

    void Update()
    {
        transform.position += direccion * velocidad * Time.deltaTime;

        Collider[] objetos = Physics.OverlapSphere(transform.position, radioAtraccion, capasAfectadas);
        foreach (Collider col in objetos)
        {
            Vector3 dirAtraccion = (transform.position - col.transform.position).normalized;

            if (col.attachedRigidbody != null)
            {
                col.attachedRigidbody.AddForce(dirAtraccion * fuerza * Time.deltaTime, ForceMode.Acceleration);
            }

            PlayerMovement jugador = col.GetComponent<PlayerMovement>();
            if (jugador != null)
            {
                jugador.AplicarFuerza(dirAtraccion * fuerza * Time.deltaTime);
            }
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Ground"))
        {
            meshGen.setPosClick(transform.position);
        }
    }


    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.magenta;
        Gizmos.DrawWireSphere(transform.position, radioAtraccion);


    }
}

