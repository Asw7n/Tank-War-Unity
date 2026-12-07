using UnityEngine;

public class PlayerAimAndShoot : MonoBehaviour
{
    public float rotationSpeed = 5f;
    public ParticleSystem MuzzleFlash; 
    public ParticleSystem BulletParticle;
    public AudioSource shootSound; 



    void Update()
    {
        Aim();
        Shoot();
    }

    void Aim()//To aim using mouse
    {

        float mouseX = Input.GetAxis("Mouse X") * rotationSpeed;
        transform.Rotate(Vector3.up * mouseX); 
    }


    void Shoot()// To Shoot using mouse
    {
        if (Input.GetMouseButton(0)) 
        {
            if (Input.GetMouseButtonDown(0)) 
            {
                if (MuzzleFlash != null)//To play Muzzleflash particle
                    MuzzleFlash.Play(); 

                if (BulletParticle != null)//To play bullet particle
                    BulletParticle.Play();

                if (shootSound != null)//To play Shootsound
                    shootSound.Play(); 
            }
        }
    }
}
