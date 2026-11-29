using UnityEngine;

public class ItemPickup : MonoBehaviour
{
    public int value = 1;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlatformServiceFactory.Get().Vibrate(30);
            GameManager.Instance.AddScore(value);
            Destroy(gameObject);
        }
    }
}
