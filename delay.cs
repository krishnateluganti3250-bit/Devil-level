using UnityEngine;

public class Trap_DelayedSpike : MonoBehaviour
{
    public float delay = 0.5f;
    public GameObject spikes;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
            Invoke(nameof(ActivateSpikes), delay);
    }

    void ActivateSpikes()
    {
        spikes.SetActive(true);
    }
}