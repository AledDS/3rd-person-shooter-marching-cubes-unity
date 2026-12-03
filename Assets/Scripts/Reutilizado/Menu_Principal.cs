using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using System;
using System.Threading;


public class MenuButton : MonoBehaviour, IPointerEnterHandler, IPointerClickHandler
{
    public AudioClip hoverSound;
    public AudioClip clickSound;
    public GameObject flechita;
    public GameObject menu_ajustes;
    private AudioSource audioSource;

    private void Start()
    {
        audioSource = GameObject.Find("SoundManager").GetComponent<AudioSource>();
        if (flechita != null) flechita.SetActive(false);
        if (menu_ajustes != null) menu_ajustes.SetActive(false);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (flechita != null) flechita.SetActive(true);
        if (hoverSound != null) audioSource.PlayOneShot(hoverSound);
    }

    public void nuevaPartida()
    {
        if (clickSound != null) audioSource.PlayOneShot(clickSound);
        Thread.Sleep(500);

        int hardMode = PlayerPrefs.GetInt("HardMode", 0); // 0 por defecto (modo normal)

        if (hardMode == 1)
        {
            PlayerPrefs.SetInt("vidas", 2); // Modo difícil
            PlayerPrefs.SetFloat("health", 50f);
            PlayerPrefs.SetFloat("tiempo", 200f);
        }
        else
        {
            PlayerPrefs.SetInt("vidas", 5); // Modo normal
            PlayerPrefs.SetFloat("health", 100f);
            PlayerPrefs.SetFloat("tiempo", 360f);
        }
        PlayerPrefs.Save();
        SceneManager.LoadScene("Terrain");
    }

    public void ajustes()
    {
        if (clickSound != null) audioSource.PlayOneShot(clickSound);
        GameObject menu_principal = GameObject.Find("menu_principal");
        if (menu_principal != null) menu_principal.SetActive(false);
        if (menu_ajustes != null) menu_ajustes.SetActive(true);
    }

    public void salir()
    {
        if (clickSound != null) audioSource.PlayOneShot(clickSound);
        Thread.Sleep(500);
        Application.Quit();
    }

    public void OnPointerClick(PointerEventData eventData)
    {

    }
}