using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform Player; // Assign Player in Inspector
    public float followOffsetX = 1f; // Camera lag behind player

    void LateUpdate()
    {
        if (Player != null)
        {
            Vector3 newPosition = transform.position;
            newPosition.x = Player.position.x + followOffsetX;
            transform.position = newPosition;
        }
    }
}
