using UnityEngine;
using System.Collections;


public class RedTarget : MonoBehaviour
{

    [SerializeField] private PointsManager points;
    public int Points;
    private bool col = true;
    

    private void OnTriggerEnter(Collider other)
    {

        if (!other.CompareTag("Bullet")) return;

        if (points != null && col)
        {
            points.AddPoints(Points);
            StartCoroutine(Cooldown());
        }

        Destroy(other.gameObject);

    }

    //cooldown para que solo detecta una de las dos balas (solucion tonteria para una cosa que no pide el ejercicio)
    IEnumerator Cooldown()
    {
        col = false;
       
        yield return new WaitForSeconds(0.2f);

        col = true;

    }

}
