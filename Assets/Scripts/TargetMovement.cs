using UnityEngine;

public class TargetMovement : MonoBehaviour
{
    [SerializeField] private Transform[] puntosMovimiento;
    [SerializeField] private float velocidadMovimiento;
    [SerializeField] private float distanciaMinima;
    private int nextTarget;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Move();
    }

    void Move()
    {
        transform.position = Vector3.MoveTowards(transform.position, puntosMovimiento[nextTarget].position, velocidadMovimiento * Time.deltaTime);

        if (Vector3.Distance(transform.position, puntosMovimiento[nextTarget].position) < distanciaMinima)
        {
            nextTarget += 1;

            if (nextTarget >= puntosMovimiento.Length)
            {
                nextTarget = 0;
            }
        }

    }

}
