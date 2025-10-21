using UnityEngine;

public class EfectoDeTiempo : MonoBehaviour
{
    public float nuevaVelocidad = 0.5f;

    public float duracion = 3f;

    private void OnTriggerEnter2D(Collider2D otroObjeto)
    {
        if (otroObjeto.CompareTag("Player"))
        {
            Time.timeScale = nuevaVelocidad;
            Invoke("RestaurarTiempo", duracion);
        }
    }

    void RestaurarTiempo()
    {
        Time.timeScale = 1f;
    }
}