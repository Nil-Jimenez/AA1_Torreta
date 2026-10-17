using System.Collections;
using UnityEngine;

public class TargetDetector : MonoBehaviour
{
    [SerializeField] private Transform Target;
    [SerializeField] private MeshRenderer TargetM;
    [SerializeField] private GameObject TargetBroken;
    [SerializeField] private float spawnTime;

    [SerializeField] private PointsManager points;

    public int score;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Bullet")) return;

        if (points != null)
            points.AddPoints(score);

       
        //desactivar diana original
        GetComponent<Collider>().enabled = false;
        TargetM.enabled = false;

        //spawneo de diana rota y destruccion de los restos a los 5
        GameObject tarjetB = Instantiate(TargetBroken, Target.position, Target.rotation);
        Destroy(tarjetB, 5);

        StartCoroutine(CooldownSpawn());
    }

    //cooldown para spawnear diana
    IEnumerator CooldownSpawn()
    {
        yield return new WaitForSeconds(spawnTime);

        //activar diana original
        GetComponent<Collider>().enabled = true;
        TargetM.enabled = true;

    }



}
