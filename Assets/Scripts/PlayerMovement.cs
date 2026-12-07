using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float rotationSpeed = 100f;
    public AudioSource movementSound;

    void Update()
    {
        float move = Input.GetAxis("Vertical") * moveSpeed * Time.deltaTime;
        transform.Translate(Vector3.forward * move);

        float rotate = Input.GetAxis("Horizontal") * rotationSpeed * Time.deltaTime;
        transform.Rotate(Vector3.up * rotate);

        // Play sound when moving, stop when idle
        if (movementSound != null)
        {
            if (move != 0 || rotate != 0)
            {
                if (!movementSound.isPlaying) movementSound.Play();
            }
            else
            {
                movementSound.Stop();
            }
        }
    }
}
