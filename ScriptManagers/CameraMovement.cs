using UnityEngine;

public class CameraMovement : MonoBehaviour
{
    public float moveSpeed = 5f; // Movement speed of the camera
    public float smoothTime = 0.3f; // Smoothness of the camera movement

    private Vector3 velocity = Vector3.zero; // Used for smooth movement (Lerp)
    
    private void Update()
    {
        // Get input from WASD keys
        float horizontalInput = Input.GetAxisRaw("Horizontal"); // A/D or Left/Right arrow keys
        float verticalInput = Input.GetAxisRaw("Vertical"); // W/S or Up/Down arrow keys

        // Calculate the movement direction
        Vector3 moveDirection = new Vector3(horizontalInput, verticalInput, 0);

        // Move the camera (smoothly) using Lerp or directly
        transform.position = Vector3.SmoothDamp(transform.position, transform.position + moveDirection, ref velocity, smoothTime, moveSpeed);
    }
}
