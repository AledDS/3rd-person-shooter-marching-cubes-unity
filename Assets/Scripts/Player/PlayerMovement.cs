using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using System.Collections.Generic;
using TMPro;


[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    public float dashForce = 15f;
    public float dashCooldown = 0.5f;
    private float lastDashTime = -999f;

    private KeyCode[] dashKeys = { KeyCode.W, KeyCode.A, KeyCode.S, KeyCode.D };
    private float doubleTapTime = 0.3f;
    private Dictionary<KeyCode, float> lastKeyPressTime = new Dictionary<KeyCode, float>();
    private Dictionary<KeyCode, Vector3> dashDirections;

    public float speed = 6.0f;
    public float gravity = -9.81f;
    public float jumpHeight = 1.5f;
    public float doubleJumpHeight = 1.5f;
    public int vida = 3;

    private bool disparo = false;
    public GameObject balaPrefab;
    public Transform puntoDisparo;
    public float fuerzaRecoil = 5f;

    public AudioSource audioSource;
    public TextMeshProUGUI puntuacionTexto;
    public Vector3 fuerzaExterna;

    private CharacterController controller;
    private Vector3 velocity;
    private Renderer rendererPlayer;
    private bool isGrounded;
    private bool dobleSalto = false;
    private int hardMode;

    public Transform groundCheck;
    public float groundDistance = 0.4f;
    public LayerMask groundMask;
    private Color colorOriginal;
    private bool estaParpadeando = false;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        rendererPlayer = GetComponentInChildren<Renderer>();
        colorOriginal = rendererPlayer.material.color;
        audioSource = GetComponent<AudioSource>();

        hardMode = PlayerPrefs.GetInt("HardMode", 0);
        

        if (hardMode == 1)
        {
            vida /= 2;
        }

        hardMode++;


        foreach (var key in dashKeys)
            lastKeyPressTime[key] = -999f;
    }

    void Update()
    {
        FueraDelMapa();

        // Check if player is grounded
        isGrounded = Physics.CheckSphere(groundCheck.position, groundDistance, groundMask);

        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f; // Pequeña fuerza hacia abajo para estar pegado al suelo
            dobleSalto = false;
        }

        // Get input
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        Vector3 move = transform.right * x + transform.forward * z;

        // Movimiento del jugador (input)
        controller.Move(move * speed * Time.deltaTime);

        // Salto
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        //Doble Salto
        if (Input.GetButtonDown("Jump") && !isGrounded && !dobleSalto)
        {
            velocity.y = Mathf.Sqrt(doubleJumpHeight * -2f * gravity);
            dobleSalto = true;
        }


        // Gravedad
        velocity.y += gravity * Time.deltaTime;

        // Aplicar gravedad y fuerza externa
        Vector3 movimientoFinal = velocity + fuerzaExterna;
        controller.Move(movimientoFinal * Time.deltaTime);

        if (Input.GetKeyDown(KeyCode.X))
        {
            if (disparo)
            { disparo = false; }
            else
            { disparo = true; }
        }

        if (Input.GetMouseButton(0) && disparo)
        {
            Disparar();

        }

        DetectarDash();

        fuerzaExterna = Vector3.Lerp(fuerzaExterna, Vector3.zero, Time.deltaTime * 3f);

    }

    public void AplicarFuerza(Vector3 fuerza)
    {
        fuerzaExterna += fuerza;
    }

    void DetectarDash()
    {
        foreach (KeyCode key in dashKeys)
        {
            if (Input.GetKeyDown(key))
            {
                float tiempoActual = Time.time;
                float tiempoUltimaPulsacion = lastKeyPressTime[key];

                if (tiempoActual - tiempoUltimaPulsacion <= doubleTapTime && tiempoActual - lastDashTime >= dashCooldown)
                {
                    // Calcula dirección dinámica según rotación actual
                    Vector3 direccionDash = Vector3.zero;

                    if (key == KeyCode.W) direccionDash = transform.forward;
                    else if (key == KeyCode.S) direccionDash = -transform.forward;
                    else if (key == KeyCode.A) direccionDash = -transform.right;
                    else if (key == KeyCode.D) direccionDash = transform.right;

                    direccionDash.y = 0f; // Evita que el dash tenga componente vertical si estás inclinado
                    AplicarFuerza(direccionDash.normalized * dashForce);

                    lastDashTime = tiempoActual;
                }

                lastKeyPressTime[key] = tiempoActual;
            }
        }
    }



    void Disparar()
    {
        if (balaPrefab == null || puntoDisparo == null) return;

        StartCoroutine(Disparo());

        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;

        Vector3 direccion;

        if (Physics.Raycast(ray, out hit))
        {
            Vector3 potencialDireccion = (hit.point - puntoDisparo.position).normalized;

            // Verificamos que el ángulo entre la dirección de disparo y forward no sea negativo
            if (Vector3.Dot(potencialDireccion, puntoDisparo.forward) > 0)
                direccion = potencialDireccion;
            else
                direccion = puntoDisparo.forward; // hacia delante si apunta mal
        }
        else
        {
            direccion = ray.direction;
        }

        // Aplicar retroceso al jugador
        fuerzaExterna -= direccion * fuerzaRecoil;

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
        rendererPlayer.material.color = Color.red;
        yield return new WaitForSeconds(0.2f);
        rendererPlayer.material.color = colorOriginal;
        estaParpadeando = false;
    }

    void Morir()
    {
        // Extraer el número actual del texto
        string texto = puntuacionTexto.text;

        int puntuacion = 0;
        string[] partes = texto.Split(':');
        if (partes.Length > 1)
        {
            int.TryParse(partes[1].Trim(), out puntuacion);
        }
        PlayerPrefs.SetInt("Puntuacion", puntuacion * hardMode);
        PlayerPrefs.Save();

        SceneManager.LoadScene("WinScreen");
        //Destroy(gameObject); 
    }

    void OnTriggerEnter(Collider other)
    {
        // Aquí podés agregar daño, efectos, etc.
        if (other.CompareTag("BulletEnemy"))
        {
            Debug.Log("El jugador fue alcanzado por una bala de mosquito!");
            TomarDaño(1);
            Destroy(other.gameObject);
        }

        if (other.CompareTag("Sword"))
        {
            Debug.Log("El jugador fue alcanzado por una espada!");
            TomarDaño(1);
            Vector3 direccionGolpe = transform.position - other.transform.position;
            Vector3 retrocesoDireccion = direccionGolpe.normalized * 5f;
            AplicarFuerza(retrocesoDireccion);
        }
    }

    private void FueraDelMapa()
    {
        if (transform.position.y < -15f)
        {
            Morir();
        }
    }

    IEnumerator Disparo()
    {
        if (!audioSource.isPlaying)
        {
            audioSource.Play();
            yield return new WaitForSeconds(audioSource.clip.length);
        }
    }

}



