using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour
{
    public int health = 100;
    public Slider healthBar; 
    public AudioClip deathSound; 
    public GameObject deathVFX;
    private AudioSource audioSource;
    public GameObject gameOverUI; 

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();

        //Healthbar
        if (healthBar != null)
        {
            healthBar.maxValue = health;
            healthBar.value = health;
        }
    }

    public void TakeDamage(int damage)
    {
        health -= damage;
        Debug.Log("Player Health: " + health);

        if (healthBar != null)
        {
            healthBar.value = health;
        }

        if (health <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        Debug.Log("Player Died!");

        // Play Death Sound
        if (deathSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(deathSound);
        }

        // Play Death VFX
        if (deathVFX != null)
        {
            Instantiate(deathVFX, transform.position, Quaternion.identity);
        }

        gameObject.SetActive(false); // Disable player
       

        AudioListener.pause = true; // Mute all sounds
        Invoke("ShowGameOverUI", 0.5f); 

        
    }


    void ShowGameOverUI()
    {
        gameOverUI.SetActive(true);//Show gameoverUI
    }

   
}
