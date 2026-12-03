using UnityEngine;
using UnityEngine.EventSystems;

public class MostrarFlechita : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public GameObject flechita;

    void Start()
    {
        if (flechita != null)
            flechita.SetActive(false);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (flechita != null)
            flechita.SetActive(true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (flechita != null)
            flechita.SetActive(false);
    }
}