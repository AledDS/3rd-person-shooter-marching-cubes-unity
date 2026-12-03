using UnityEngine;
using Unity.Cinemachine;

public class PausaJuego : MonoBehaviour
{
    public GameObject panelPausa;
    public GameObject camaraVirtual; // Cámara con el componente CinemachineVirtualCamera
    private bool pausado = false;

    private PlayerMovement movimientoJugador; // o tu script de movimiento
    private CinemachineInputProvider inputProvider; // si usás InputSystem
    private MonoBehaviour camaraJugadorControl; // si tenés script personalizado de cámara

    void Start()
    {
        movimientoJugador = FindObjectOfType<PlayerMovement>();
        inputProvider = camaraVirtual.GetComponent<CinemachineInputProvider>();
        camaraJugadorControl = FindObjectOfType<CamaraJugadorControl>(); // reemplaza por tu script si usás uno propio
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            pausado = !pausado;

            // Activar panel
            panelPausa.SetActive(pausado);

            // Pausar el tiempo
            Time.timeScale = pausado ? 0f : 1f;

            // Cursor
            Cursor.lockState = pausado ? CursorLockMode.None : CursorLockMode.Locked;
            Cursor.visible = pausado;

            // Desactivar control de cámara (opcional)
            if (inputProvider != null)
                inputProvider.enabled = !pausado;

            if (camaraJugadorControl != null)
                camaraJugadorControl.enabled = !pausado;

            if (movimientoJugador != null)
                movimientoJugador.enabled = !pausado;
        }
    }
}
