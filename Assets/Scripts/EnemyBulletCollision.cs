using UnityEngine;

public class EnemyBulletCollision : MonoBehaviour
{
    public int damage = 10; // Damage per hit

    void OnParticleCollision(GameObject other)
    {
        PlayerHealth player = other.GetComponent<PlayerHealth>();
        if (player != null)
        {
            player.TakeDamage(damage);
        }
    }
}
