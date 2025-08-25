using UnityEngine;

public class collectible : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            GameManager.instance.AddScore(1);
            Destroy(transform.parent.gameObject); // Hapus coin lengkap
        }
    }
}
