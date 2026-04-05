using UnityEngine;

public class CamaraSeguimiento : MonoBehaviour
{
    public Transform objetivo;
    public Vector3 offset = new Vector3(0f, 10f, -10f);
    public float suavizado = 5f;

    void LateUpdate()
    {
        if (objetivo == null) return;

        Vector3 posicionDeseada = objetivo.position + Quaternion.Euler(0, 45, 0) * offset;

        transform.position = Vector3.Lerp(transform.position, posicionDeseada, suavizado * Time.deltaTime);

        //transform.LookAt(objetivo);
        transform.rotation = Quaternion.Euler(35f, 45f, 0f);
    }
}