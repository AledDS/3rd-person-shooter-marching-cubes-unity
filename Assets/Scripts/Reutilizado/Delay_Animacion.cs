using UnityEngine;

public class AnimationDelay : MonoBehaviour
{
    public Animator animator;      // El Animator que quieres controlar
    public string animationName;   // El nombre de la animación que quieres reproducir
    public float delay;     // Tiempo de espera antes de empezar

    private void Start()
    {
        StartCoroutine(StartAnimationAfterDelay());
    }

    private System.Collections.IEnumerator StartAnimationAfterDelay()
    {
        yield return new WaitForSeconds(delay);
        animator.Play(animationName);
    }
}