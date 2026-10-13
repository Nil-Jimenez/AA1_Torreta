using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class RedTarget : MonoBehaviour
{

    [SerializeField] private PointsManager points;
    public int Points;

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

        if (points != null)
        {
            points.AddPoints(Points);
        }

        Destroy(other.gameObject);

    }
}
