using UnityEngine;

public class CamaraJugadorControl : MonoBehaviour
{
    public Transform jugador;
    public Transform pivotCamara;
    public float sensibilidad = 2f;
    public float suavizado = 8f;

    private float rotX = 0f;
    private float rotY = 0f;

    private bool camaraActiva = true;

    void Start()
    {
        ActivarCamara(true);
    }

    void Update()
    {
        // Alternar cámara con Escape
        if (Input.GetKeyDown(KeyCode.C))
        {
            camaraActiva = !camaraActiva;
            ActivarCamara(camaraActiva);
        }

        if (!camaraActiva)
            return;

        float mouseX = Input.GetAxis("Mouse X") * sensibilidad;
        float mouseY = Input.GetAxis("Mouse Y") * sensibilidad;

        rotY += mouseX;
        rotX -= mouseY;
        rotX = Mathf.Clamp(rotX, -80f, 80f);

        // Rotar jugador horizontalmente
        Quaternion rotJugador = Quaternion.Euler(0f, rotY, 0f);
        jugador.rotation = Quaternion.Slerp(jugador.rotation, rotJugador, Time.deltaTime * suavizado);

        // Rotar cámara verticalmente
        pivotCamara.localRotation = Quaternion.Euler(rotX, 0f, 0f);
    }

    void ActivarCamara(bool activar)
    {
        if (activar)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
        else
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }
}
