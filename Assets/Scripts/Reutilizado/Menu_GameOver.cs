using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class Menu_GameOver : MonoBehaviour, IPointerEnterHandler

{
    public AudioClip clickSound;
    public AudioClip hoverSound;
    private AudioSource audioSource;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        audioSource = GameObject.Find("SoundManager").GetComponent<AudioSource>();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (hoverSound != null) audioSource.PlayOneShot(hoverSound);
    }

    public void MenuPrincipal()
    {
        if (clickSound != null) audioSource.PlayOneShot(clickSound);
        SceneManager.LoadScene("MenuPrincipal");
    }

    
}
