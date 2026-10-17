using UnityEngine;

public class TargetMovement : MonoBehaviour
{
    [SerializeField] private Transform[] puntosMovimiento;
    [SerializeField] private float velocidadMovimiento;
    [SerializeField] private float distanciaMinima;
    private int nextTarget;

    void Update()
    {   
        //mover la posicion actual hacia la posicion del siguiente punto del array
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
