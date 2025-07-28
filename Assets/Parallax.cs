using UnityEngine;

public class ParallaxEffect : MonoBehaviour
{
    public float parallaxSpeed = 0.5f; // Speed of the parallax effect
    public float spriteWidth; // Width of the sprite
    private Transform cameraTransform;
    private Vector3 lastCameraPosition;

    void Start()
    {
        cameraTransform = Camera.main.transform;
        lastCameraPosition = cameraTransform.position;

        // Calculate the sprite's width
        SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
        spriteWidth = spriteRenderer.bounds.size.x;
    }

    void Update()
    {
        Vector3 deltaMovement = cameraTransform.position - lastCameraPosition;
        transform.position += new Vector3(deltaMovement.x * parallaxSpeed, 0, 0);
        lastCameraPosition = cameraTransform.position;

        // Loop the sprite when it's out of view
        if (cameraTransform.position.x > transform.position.x + spriteWidth)
        {
            transform.position += new Vector3(spriteWidth * 2, 0, 0);
        }
        else if (cameraTransform.position.x < transform.position.x - spriteWidth)
        {
            transform.position -= new Vector3(spriteWidth * 2, 0, 0);
        }
    }
}
