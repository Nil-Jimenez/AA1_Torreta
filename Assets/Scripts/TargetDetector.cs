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
        //si no es una bala, return
        if (!other.CompareTag("Bullet")) return;

        //aplica punts i el so
        if (points != null)
            points.AddPoints(score);

       
        //afageix en clon de la diana trencada
        GameObject tarjetB = Instantiate(TargetBroken, Target.position, Target.rotation);

        //Desactiva el collider/mesh de la diana original
        GetComponent<Collider>().enabled = false;
        TargetM.enabled = false;

        //destrueix el restes de les altres dianes
        Destroy(tarjetB, 5);

        //s'activa la coroutine per spawnejar la diana original amb el collider i la mesh activada
        StartCoroutine(CooldownSpawn());
    }

    IEnumerator CooldownSpawn()
    {
        yield return new WaitForSeconds(spawnTime);

        GetComponent<Collider>().enabled = true;
        TargetM.enabled = true;

    }



}
