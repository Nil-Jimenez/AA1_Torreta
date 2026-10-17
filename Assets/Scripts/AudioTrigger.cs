using System.Collections.Generic;
using UnityEngine;

public class AudioTrigger : MonoBehaviour
{
    [SerializeField] private List<AudioSource> audios = new List<AudioSource>();

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Bullet")) return;

        foreach (var src in audios)
        {
            if (src != null) src.Play();
        }
    }
   
}
