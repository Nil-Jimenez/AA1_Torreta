using UnityEngine;
using System.Collections;


public class RedTarget : MonoBehaviour
{

    [SerializeField] private PointsManager points;
    public int Points;
    private bool col = true;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {

        if (!other.CompareTag("Bullet")) return;

        if (points != null && col)
        {
            points.AddPoints(Points);
        }
        StartCoroutine(Cooldown());

        Destroy(other.gameObject);

    }

    IEnumerator Cooldown()
    {
        col = false;
       
        yield return new WaitForSeconds(0.2f);

        col = true;

    }

}
