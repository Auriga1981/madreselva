using UnityEngine;

public class Movimiento : MonoBehaviour
{
    [Header("Coyote Time")]
    public float tiempoCoyote = 0.15f;
    private float tiempoUltimoSuelo;

    [Header("Movimiento")]
    public float velocidadMovimiento = 4f;
    public float velocidadCorrer = 7f;
    public Camera camara;

    [Header("Control en el aire")]
    public float multiplicadorControlAereo = 4f;

    [Header("Salto")]
    public float fuerzaSalto = 6f;
    public float multiplicadorCaida = 2.5f;

    private Rigidbody rb;

    private Vector3 direccionMovimiento;
    private bool corriendo;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        if (camara == null)
            camara = Camera.main;
    }

    void Update()
    {
        LeerInput();
        GestionarSalto();

        if (Input.GetKeyDown(KeyCode.H))
        {
            GetComponent<JugadorStats>()?.RecibirDanio(10);
        }
    }

    void FixedUpdate()
    {
        AplicarMovimiento();
        AplicarCaidaMejorada();
    }

    void LeerInput()
    {
        float x = 0f;
        float z = 0f;
        corriendo = false;

        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
            x = -1f;
        //Debug.Log(ObtenerDireccionMovimiento);

        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
            x = 1f;

        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow))
            z = 1f;

        if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow))
            z = -1f;

        // Dirección relativa a la cámara
        Vector3 forward = camara.transform.forward;
        Vector3 right = camara.transform.right;

        // Quitamos la inclinación vertical
        forward.y = 0f;
        right.y = 0f;

        forward.Normalize();
        right.Normalize();

        direccionMovimiento = (forward * z + right * x).normalized;

        if (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift))
            corriendo = true;
    }

    void GestionarSalto()
    {
        if (Input.GetKeyDown(KeyCode.Space) && EstaEnSuelo())
        {
            rb.linearVelocity = new Vector3(
                rb.linearVelocity.x,
                fuerzaSalto,
                rb.linearVelocity.z
            );
        }

        if (Input.GetKeyUp(KeyCode.Space) && rb.linearVelocity.y > 0f)
        {
            rb.linearVelocity = new Vector3(
                rb.linearVelocity.x,
                rb.linearVelocity.y * 0.5f,
                rb.linearVelocity.z
            );
        }
    }

    void AplicarMovimiento()
    {
        float velocidadActual = corriendo ? velocidadCorrer : velocidadMovimiento;
        Vector3 velocidadDeseada = direccionMovimiento * velocidadActual;
        Vector3 velocidadActualRb = rb.linearVelocity;

        if (EstaEnSuelo())
        {
            velocidadActualRb.x = velocidadDeseada.x;
            velocidadActualRb.z = velocidadDeseada.z;
        }
        else
        {
            velocidadActualRb.x = Mathf.Lerp(
                velocidadActualRb.x,
                velocidadDeseada.x,
                multiplicadorControlAereo * Time.fixedDeltaTime
            );

            velocidadActualRb.z = Mathf.Lerp(
                velocidadActualRb.z,
                velocidadDeseada.z,
                multiplicadorControlAereo * Time.fixedDeltaTime
            );
        }

        rb.linearVelocity = velocidadActualRb;
    }

    void AplicarCaidaMejorada()
    {
        if (rb.linearVelocity.y < 0f)
        {
            rb.linearVelocity += Vector3.up * Physics.gravity.y * (multiplicadorCaida - 1f) * Time.fixedDeltaTime;
        }
    }

    bool EstaEnSuelo()
    {
        if (Mathf.Abs(rb.linearVelocity.y) < 0.01f)
        {
            tiempoUltimoSuelo = Time.time;
            return true;
        }

        return (Time.time - tiempoUltimoSuelo) <= tiempoCoyote;
    }

    public Vector3 ObtenerDireccionMovimiento()
    {
        return direccionMovimiento;
    }

    public bool EstaCorriendo()
    {
        return corriendo;
    }
}