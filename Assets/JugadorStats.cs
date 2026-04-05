using UnityEngine;

public class JugadorStats : MonoBehaviour
{
    [Header("Vida")]
    public int vidaMax = 100;
    public int vidaActual;

    [Header("Magia")]
    public int magiaMax = 50;
    public int magiaActual;

    void Start()
    {
        vidaActual = vidaMax;
        magiaActual = magiaMax;
    }

    public void RecibirDanio(int cantidad)
    {
        vidaActual -= cantidad;

        if (vidaActual <= 0)
        {
            vidaActual = 0;
            Morir();
        }

        Debug.Log("Vida: " + vidaActual);
    }

    public void UsarMagia(int cantidad)
    {
        if (magiaActual >= cantidad)
        {
            magiaActual -= cantidad;
            Debug.Log("Magia: " + magiaActual);
        }
        else
        {
            Debug.Log("No hay suficiente magia");
        }
    }

    void Morir()
    {
        Debug.Log("El jugador ha muerto");
        // Aquí luego pondremos animación o reinicio
    }
}