using UnityEngine;

public class ParallaxEffect : MonoBehaviour
{
    public Transform cameraTransform;  // Referencia a la cámara
    public float parallaxFactor = 0.5f; // Factor de la velocidad del movimiento

    private Vector3 previousCameraPosition;

    void Start()
    {
        // Inicializar la posición previa de la cámara
        previousCameraPosition = cameraTransform.position;
    }

    void Update()
    {
        // Calcular el desplazamiento de la cámara
        Vector3 cameraMovement = cameraTransform.position - previousCameraPosition;

        // Mover el objeto vacío en función del desplazamiento de la cámara, pero con menor velocidad
        transform.position += cameraMovement * parallaxFactor;

        // Actualizar la posición previa de la cámara para el siguiente frame
        previousCameraPosition = cameraTransform.position;
    }
}
