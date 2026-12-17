using AH2715;
using JetBrains.Annotations;
using UnityEngine;

public class Collector : MonoBehaviour
{
    
    public void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out ICollectible  collectible))
        {
            collectible.Collect();
        }
    }

}