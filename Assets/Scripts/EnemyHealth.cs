using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    public int health = 50;
    public GameObject explosionVFX;
    public AudioSource explosionSoundPrefab;
    public GameObject hitEffect;
    public bool isDamageHappen;
    ScoreManager scoreManager;
    public AudioSource shootSound; 

    void OnParticleCollision(GameObject other)//Take damage from player
    {
        if (other.CompareTag("Bullet"))
        {
            
            TakeDamage(10);
        }
    }

    public void TakeDamage(int damage)
    {
        isDamageHappen = true;
        health -= damage;
        Debug.Log(gameObject.name + " Health: " + health);

        
        if (hitEffect != null)//To play hit effect
        {
            Vector3 spawnPos = transform.position + Vector3.up * 1f; 
            GameObject effect = Instantiate(hitEffect, spawnPos, Quaternion.identity, transform);
            Destroy(effect, 1f);
        }

        if (health <= 0)//Destroy enemy object
        {
            Die();
        }
    }

    void Die()
    {
        ScoreManager.Instance.AddScore(10);
        if (explosionVFX != null)// To play Explosion vfx
        {
            Instantiate(explosionVFX, transform.position, Quaternion.identity);
        }

        if (explosionSoundPrefab != null)
        {
            AudioSource explosionSound = Instantiate(explosionSoundPrefab, transform.position, Quaternion.identity);
            explosionSound.Play();
            Destroy(explosionSound.gameObject, explosionSound.clip.length);
        }
        if (shootSound != null && shootSound.isPlaying)
        {
            shootSound.Stop(); //TO stop shootsound
        }

        Destroy(gameObject);
    }
}
