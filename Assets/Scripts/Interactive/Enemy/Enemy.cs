using UnityEngine;
using TMPro;

public class Enemy : MonoBehaviour
{
    [Header("Lógica")]
    public Transform objetivo;

    [Header("Combate")]
    public int vida = 3;
    public float tiempoEntreAtaques = 1.5f;
    public float distanciaAtaque = 1.5f;
    public int dañoAtaque = 1;

    [Header("Movimiento")]
    public float velocidad = 5f;

    public TMP_Text puntuacionTexto;
    public int puntuacion = 2;

    private float tiempoSiguienteAtaque;
    private Rigidbody rb;
    private Renderer rendererEnemy;
    private Color colorOriginal;
    private Animator anim;
    private bool estaParpadeando = false;
    private bool dead = false;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rendererEnemy = GetComponentInChildren<Renderer>();
        colorOriginal = rendererEnemy.material.color;
        anim = GetComponent<Animator>();

        if (objetivo == null)
        {
            Debug.LogWarning("No hay objetivo asignado.");
        }
    }

    public void Inicializar(Transform objetivo, TextMeshProUGUI puntuacionUI)
    {
        this.objetivo = objetivo;
        this.puntuacionTexto = puntuacionUI;
    }

    void FixedUpdate()
    {
        if (objetivo == null) return;

        FueraDelMapa();

        Vector3 direccion = (objetivo.position - transform.position);
        direccion.y = 0; // solo moverse en XZ
        float distancia = direccion.magnitude;

        if (distancia > distanciaAtaque)
        {
            Vector3 direccionNormalizada = direccion.normalized;
            Vector3 nuevaPos = rb.position + direccionNormalizada * velocidad * Time.fixedDeltaTime;
            rb.MovePosition(nuevaPos);

            // Rotar hacia el objetivo
            if (direccionNormalizada != Vector3.zero)
            {
                Quaternion rotacionDeseada = Quaternion.LookRotation(direccionNormalizada);
                transform.rotation = Quaternion.Slerp(transform.rotation, rotacionDeseada, Time.deltaTime * 10f);
            }
        }
        else
        {
            // Está en rango para atacar
            if (Time.time >= tiempoSiguienteAtaque)
            {
                Atacar();
                tiempoSiguienteAtaque = Time.time + tiempoEntreAtaques;
            }
        }
    }

    void Atacar()
    {
        // Aquí puedes poner animación, sonido, etc.
        Debug.Log("Atacando al objetivo");
        anim.SetTrigger("Attack");

    }

    public void TomarDaño(int cantidad)
    {
        if (estaParpadeando) return;

        vida -= cantidad;
        StartCoroutine(ParpadearRojo());

        if (vida <= 0)
        {
            Morir();
        }
    }

    private System.Collections.IEnumerator ParpadearRojo()
    {
        estaParpadeando = true;
        rendererEnemy.material.color = Color.red;
        yield return new WaitForSeconds(0.2f);
        rendererEnemy.material.color = colorOriginal;
        estaParpadeando = false;
    }

    void Morir()
    {
        if (!dead)
        {
            this.enabled = false;
            rb.constraints = RigidbodyConstraints.None;
            //Destroy(gameObject, 2f);
            SumarPuntos(puntuacion);
            dead = true;
            GameObject obj = GameObject.Find("LevelManager");
            obj.GetComponent<GeneradorDeNivel>().reducirNumEnemigos();
        }
    }

    public void SumarPuntos(int cantidad)
    {
        // Extraer el número actual del texto
        string texto = puntuacionTexto.text;

        // Asume que el texto es algo como "Puntuación: 150"
        int puntosActuales = 0;
        string[] partes = texto.Split(':');
        if (partes.Length > 1)
        {
            int.TryParse(partes[1].Trim(), out puntosActuales);
        }

        // Sumar puntos
        int nuevaPuntuacion = puntosActuales + cantidad;

        // Actualizar el texto
        puntuacionTexto.text = "Puntuación: " + nuevaPuntuacion;
    }

    private void FueraDelMapa()
    {
        if (transform.position.y < -15f)
        {
            GameObject obj = GameObject.Find("LevelManager");
            obj.GetComponent<GeneradorDeNivel>().reducirNumEnemigos();
            Destroy(gameObject);
        }
    }

    /*private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Bullet"))
        {
            TomarDaño(1);
            Destroy(other.gameObject);
        }
    }*/
}
