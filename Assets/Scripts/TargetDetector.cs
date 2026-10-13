using System.Collections;
using UnityEngine;

public class TargetDetector : MonoBehaviour
{
    [SerializeField] private Transform Target;
    [SerializeField] private MeshRenderer TargetM;
    [SerializeField] private GameObject TargetBroken;
    [SerializeField] private float spawnTime;
    [SerializeField] private AudioSource lego;
    [SerializeField] private PointsManager points;

    public int score;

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
            points.AddPoints(score);
        }

        if(lego != null)
        {
            lego.Play();

        }

        GameObject tarjetB = Instantiate(TargetBroken, Target.position, Target.rotation);
        GetComponent<Collider>().enabled = false;

        TargetM.enabled = false;
        Destroy(tarjetB, 5);
        StartCoroutine(CooldownSpawn());
    }

    IEnumerator CooldownSpawn()
    {
        yield return new WaitForSeconds(spawnTime);

        GetComponent<Collider>().enabled = true;
        TargetM.enabled = true;

    }



}
