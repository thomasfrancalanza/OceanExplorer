using UnityEngine;

public class DestroyProjectile : MonoBehaviour
{
    void OnBecameInvisible()
    {
        Destroy(gameObject);
    }
}
