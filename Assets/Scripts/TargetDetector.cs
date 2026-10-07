using System.Collections;
using UnityEngine;

public class TargetDetector : MonoBehaviour
{
    [SerializeField] private Transform Target;
    [SerializeField] private MeshRenderer TargetM;
    [SerializeField] private GameObject TargetBroken;
    [SerializeField] private float spawnTime;
    [SerializeField] private AudioSource lego;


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
        lego.Play();
        GameObject tarjetB = Instantiate(TargetBroken, Target.position, Target.rotation);
        GetComponent<Collider>().enabled = false;
        TargetM.enabled = false;
        StartCoroutine(CooldownSpawn());
    }

    IEnumerator CooldownSpawn()
    {
        yield return new WaitForSeconds(spawnTime);

        GetComponent<Collider>().enabled = true;
        TargetM.enabled = true;

    }



}
