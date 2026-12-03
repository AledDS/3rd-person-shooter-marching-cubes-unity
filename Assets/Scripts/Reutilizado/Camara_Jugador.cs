using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform player;       // El jugador que seguimos
    public float followSpeed = 5f;  // Velocidad de seguimiento
    public float minX;         // Límite mínimo en X (nunca irá más a la izquierda de esto)
    public float maxX;

    private void LateUpdate()
    {
        if (player == null) return;

        // Calcular la posición objetivo en X, respetando el mínimo
        float targetX = Mathf.Clamp(player.position.x, minX, maxX);

        // Crear la nueva posición (sólo cambia en X)
        Vector3 targetPosition = new Vector3(targetX, transform.position.y, transform.position.z);

        // Interpolar suavemente usando Lerp y deltaTime
        transform.position = Vector3.Lerp(transform.position, targetPosition, followSpeed * Time.deltaTime);
    }
}