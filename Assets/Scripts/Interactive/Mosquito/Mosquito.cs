using UnityEngine;
using TMPro;

public class MosquitoVolador : MonoBehaviour
{
    [Header("Lógica")]
    public Transform objetivo;
    public GameObject balaPrefab;
    public Transform puntoDisparo;

    [Header("Combate")]
    public int vida = 3;
    public float tiempoEntreDisparos = 1.5f;
    public float distanciaDisparo = 5.5f;

    [Header("Movimiento")]
    public float distanciaIdeal = 5f;
    public float velocidadMaxima = 10f;
    public float velocidadMinima = 1f;
    public float alturaDeseada = 2.5f;

    public TMP_Text puntuacionTexto;
    public int puntuacion = 1;

    private float tiempoDisparo;
    private Rigidbody rb;
    private Renderer rendererMosquito;
    private Color colorOriginal;
    private bool estaParpadeando = false;
    private bool dead = false;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rendererMosquito = GetComponentInChildren<Renderer>();
        colorOriginal = rendererMosquito.material.color;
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

        Vector3 posicionObjetivo = objetivo.position + Vector3.up * alturaDeseada;
        float distancia = Vector3.Distance(rb.position, posicionObjetivo);
        float velocidad = CalcularVelocidadDifusa(distancia);

        Vector3 direccion = (posicionObjetivo - rb.position).normalized;
        float flotacion = Mathf.Sin(Time.time * 3f) * 0.2f;
        Vector3 movimiento = direccion * velocidad + Vector3.up * flotacion;

        rb.MovePosition(rb.position + movimiento * Time.fixedDeltaTime);

        Vector3 mirarHacia = objetivo.position - transform.position;
        mirarHacia.y = 0;
        if (mirarHacia != Vector3.zero)
        {
            Quaternion rotacionDeseada = Quaternion.LookRotation(mirarHacia);
            transform.rotation = Quaternion.Slerp(transform.rotation, rotacionDeseada, Time.deltaTime * 5f);
        }

        if (distancia <= distanciaDisparo && Time.time >= tiempoDisparo)
        {
            Disparar();
            tiempoDisparo = Time.time + tiempoEntreDisparos;
        }
    }

    float CalcularVelocidadDifusa(float distancia)
    {
        float dif = Mathf.Abs(distancia - distanciaIdeal);
        if (dif > 10f) return velocidadMaxima;
        if (dif > 5f) return Mathf.Lerp(velocidadMaxima, velocidadMinima, (dif - 5f) / 5f);
        if (dif > 1f) return Mathf.Lerp(velocidadMinima, 0.5f, (dif - 1f) / 4f);
        return 0f;
    }

    void Disparar()
    {
        if (balaPrefab == null || puntoDisparo == null || objetivo == null) return;

        Collider objetivoCollider = objetivo.GetComponent<Collider>();
        if (objetivoCollider == null) return;

        // Dirección hacia el centro del collider
        Vector3 centroDelCollider = objetivoCollider.bounds.center;
        Vector3 direccion = (centroDelCollider - puntoDisparo.position).normalized;

        // Instanciar y disparar la bala
        GameObject bala = Instantiate(balaPrefab, puntoDisparo.position, Quaternion.LookRotation(direccion));
        bala.GetComponent<BalaMosquito>()?.Inicializar(direccion);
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
        rendererMosquito.material.color = Color.red;
        yield return new WaitForSeconds(0.2f);
        rendererMosquito.material.color = colorOriginal;
        estaParpadeando = false;
    }

    void Morir()
    {
        if (!dead)
        {
            this.enabled = false;
            Collider col = GetComponent<Collider>();
            if (col != null) col.enabled = true;
            rb.useGravity = true;
            SumarPuntos(puntuacion);
            dead = true;
            GameObject obj = GameObject.Find("LevelManager");
            obj.GetComponent<GeneradorDeNivel>().reducirNumEnemigos();
        }
    //Destroy(gameObject); 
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

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Bullet"))
        {
            Debug.Log("Bala recibida");
            TomarDaño(1);
            Destroy(other.gameObject);
        }
    }

    private void FueraDelMapa ()
    {
        if (transform.position.y < -15f)
        {
            GameObject obj = GameObject.Find("LevelManager");
            obj.GetComponent<GeneradorDeNivel>().reducirNumEnemigos();
            Destroy(gameObject);
        }
    }
}



