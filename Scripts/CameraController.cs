using UnityEngine;

public class CameraController : MonoBehaviour
{
    public Transform player;

    void LateUpdate()
    {
        Vector3 position = transform.position;
        position.y = player.position.y;
        transform.position = position;
    }
}
