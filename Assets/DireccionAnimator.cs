using UnityEngine;

public class DireccionAnimator : MonoBehaviour
{
    public Movimiento movimiento;
    private Animator animator;

    void Start()
    {
        animator = GetComponent<Animator>();

        // Estado inicial
        animator.SetBool("moviendo", false);
        animator.SetInteger("direccion", 3); // Sur
    }

    void Update()
    {
        if (movimiento == null || animator == null) return;

        Vector3 dir = movimiento.ObtenerDireccionMovimiento();

        bool moviendo = dir != Vector3.zero;
        animator.SetBool("moviendo", moviendo);

        if (!moviendo)
            return;

        int direccion = ObtenerDireccion4(dir);
        animator.SetInteger("direccion", direccion);
    }

    int ObtenerDireccion4(Vector3 dir)
    {
        float angulo = Mathf.Atan2(dir.x, dir.z) * Mathf.Rad2Deg;

        if (angulo < 0f)
            angulo += 360f;

        if (angulo >= 315f || angulo < 45f)
            return 3; // Sur
        else if (angulo >= 45f && angulo < 135f)
            return 2; // Oeste
        else if (angulo >= 135f && angulo < 225f)
            return 1; // Norte
        else
            return 0; // Este
    }
}