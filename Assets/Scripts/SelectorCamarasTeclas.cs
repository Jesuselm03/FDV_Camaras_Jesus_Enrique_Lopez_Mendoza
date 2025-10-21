using UnityEngine;

public class SelectorCamarasTeclas : MonoBehaviour
{
    public GameObject camaraVirtual1;
    public GameObject camaraVirtual2;

    void Start()
    {
        camaraVirtual1.SetActive(true);
        camaraVirtual2.SetActive(false);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            camaraVirtual1.SetActive(true);
            camaraVirtual2.SetActive(false);
        }

        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            camaraVirtual1.SetActive(false);
            camaraVirtual2.SetActive(true);
        }
    }
}