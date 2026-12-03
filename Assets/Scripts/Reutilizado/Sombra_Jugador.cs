using UnityEngine;

public class PlayerShadow : MonoBehaviour
{
    public Transform player;                  // Referencia al jugador
    public LayerMask groundLayer;             // Capa que representa el suelo
    public float maxShadowDistance = 7f;      // Máxima distancia para buscar suelo
    public Vector3 shadowOffset = Vector3.zero; // Offset de la sombra respecto al punto de contacto

    private SpriteRenderer spriteRenderer;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        RaycastHit2D hit = Physics2D.Raycast(player.position, Vector2.down, maxShadowDistance, groundLayer);

        if (hit.collider != null)
        {
            // Posiciona la sombra en el punto de contacto
            transform.position = (Vector3)hit.point + shadowOffset;

            // Opcional: ajusta la opacidad según la distancia al suelo
            float distance = Vector2.Distance(player.position, hit.point);
            float alpha = Mathf.Clamp01(1f - (distance / maxShadowDistance));
            Color color = spriteRenderer.color;
            color.a = alpha;
            spriteRenderer.color = color;
        }
        else
        {
            // Si no hay suelo debajo, oculta la sombra
            Color color = spriteRenderer.color;
            color.a = 0f;
            spriteRenderer.color = color;
        }
    }
}
