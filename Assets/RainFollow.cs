using UnityEngine;

public class RainFollow : MonoBehaviour
{
    public Transform player;     // Player or camera
    public float height = 15f;   // Height above player

    void LateUpdate()
    {
        if (player != null)
        {
            transform.position = new Vector3(
                player.position.x,
                player.position.y + height,
                player.position.z
            );
        }
    }
}