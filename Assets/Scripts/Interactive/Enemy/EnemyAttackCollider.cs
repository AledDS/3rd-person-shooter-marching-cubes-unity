using UnityEngine;

public class EnemyAttackCollider : MonoBehaviour
{
    public BoxCollider ataqueCollider;
    public Vector3 tamañoNormal = new Vector3(1, 1, 1);
    public Vector3 tamañoAtaque = new Vector3(2, 2, 2);

    void Start()
    {
        if (ataqueCollider == null)
            ataqueCollider = GetComponent<BoxCollider>();

        ataqueCollider.size = tamañoNormal;
    }

    // Método para agrandar el collider (lo llamará el Animation Event)
    public void AgrandarCollider()
    {
        ataqueCollider.size = tamañoAtaque;
    }

    // Método para volver al tamaño normal (lo llamará el Animation Event)
    public void ResetearCollider()
    {
        ataqueCollider.size = tamañoNormal;
    }
}

