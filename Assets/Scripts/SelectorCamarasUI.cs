using UnityEngine;

public class SelectorCamarasUI : MonoBehaviour
{
    public GameObject camaraVirtual1;
    public GameObject camaraVirtual2;

    void Start()
    {
        ActivarCamara1();
    }

    public void ActivarCamara1()
    {
        camaraVirtual1.SetActive(true);
        camaraVirtual2.SetActive(false);
    }

    public void ActivarCamara2()
    {
        camaraVirtual1.SetActive(false);
        camaraVirtual2.SetActive(true);
    }
}