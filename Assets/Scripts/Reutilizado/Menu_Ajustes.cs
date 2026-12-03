using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;  // ¡Importante para usar TMP_Dropdown!

public class SettingsMenu : MonoBehaviour
{
    public Slider generalVolumeSlider;     // Volumen general
    public TMP_Dropdown resolutionDropdown; // ¡Usamos TMP_Dropdown!
    public Toggle hardModeToggle;          // Modo difícil
    public GameObject menu_principal;

    private AudioSource audioSource;

    private void Start()
    {
        audioSource = GameObject.Find("SoundManager").GetComponent<AudioSource>();

        // Cargar configuraciones guardadas si existen
        generalVolumeSlider.value = PlayerPrefs.GetFloat("GeneralVolume", 1f);
        hardModeToggle.isOn = PlayerPrefs.GetInt("HardMode", 0) == 1;

        // Configurar eventos
        generalVolumeSlider.onValueChanged.AddListener(SetGeneralVolume);
        resolutionDropdown.onValueChanged.AddListener(ChangeResolution);
        hardModeToggle.onValueChanged.AddListener(ToggleHardMode);
    }

    public void SetGeneralVolume(float value)
    {
        AudioListener.volume = value;
        PlayerPrefs.SetFloat("GeneralVolume", value);
    }
        
    public void ChangeResolution(int resolutionIndex)
    {
        switch (resolutionIndex)
        {
            case 0:
                Screen.SetResolution(1920, 1080, true);
                break;
            case 1:
                Screen.SetResolution(1280, 720, true);
                break;
            case 2:
                Screen.SetResolution(800, 600, true);
                break;
        }
    }

    public void ToggleHardMode(bool isHard)
    {
        PlayerPrefs.SetInt("HardMode", isHard ? 1 : 0);
    }

    // Cambiar a la escena principal (botón "Atrás")
    public void VolverAlMenu()
    {
        GameObject menu_ajustes = GameObject.Find("menu_ajustes");
        if (menu_ajustes != null) menu_ajustes.SetActive(false);
        if (menu_principal != null) menu_principal.SetActive(true);
    }

    public void ApplySettings()
    {
        SceneManager.LoadScene("GameScene");
    }

    public void CloseSettings()
    {
        gameObject.SetActive(false);
    }
}