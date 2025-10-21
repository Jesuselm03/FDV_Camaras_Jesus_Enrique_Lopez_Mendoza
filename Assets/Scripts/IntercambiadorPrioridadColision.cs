using UnityEngine;
using Unity.Cinemachine;

public class IntercambiadorPrioridadColision : MonoBehaviour
{
    public CinemachineCamera camaraConfinada;
    public CinemachineCamera camaraLibre;

    private int prioridadAlta = 11;
    private int prioridadBaja = 10;

    private void OnTriggerEnter2D(Collider2D otroObjeto)
    {
        if (otroObjeto.CompareTag("Player"))
        {
            bool laConfinadaEsActiva = camaraConfinada.Priority > camaraLibre.Priority;

            if (laConfinadaEsActiva)
            {
                camaraConfinada.Priority = prioridadBaja;
                camaraLibre.Priority = prioridadAlta;
            }
            else
            {
                camaraConfinada.Priority = prioridadAlta;
                camaraLibre.Priority = prioridadBaja;
            }
        }
    }
}