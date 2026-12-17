using AH2715;
using JetBrains.Annotations;
using UnityEngine;

public class Collector : MonoBehaviour
{
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip pickupSound;

    public void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out ICollectible  collectible))
        {
            collectible.Collect();
            audioSource.PlayOneShot(pickupSound);
        }
    }

}