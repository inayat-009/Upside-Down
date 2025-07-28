using UnityEngine;

public class GroundRepeater : MonoBehaviour
{
    public float groundWidth = 10f; // Width of the ground segment
    public Transform player; // Assign the player in the Inspector
    public float destroyDistance = 25f; // Distance behind the player before destruction

    void Update()
    {
        // Move ground segment forward when it's behind the player
        if (transform.position.x + groundWidth / 2 < player.position.x)
        {
            Vector3 newPos = transform.position;
            newPos.x += groundWidth * 2;
            transform.position = newPos;
        }

        // Destroy ground segments that are far behind the player
        if (transform.position.x + groundWidth < player.position.x - destroyDistance)
        {
            Destroy(gameObject);
        }
    }
}
