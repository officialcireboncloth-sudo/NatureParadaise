using UnityEngine;

public class CameraController : MonoBehaviour
{
    public Transform playerPos;

    public float offsetX = 0f;
    public float offsetY = 4.87f;
    public float offsetZ = -5.05f;

    void Start()
    {
        transform.rotation = Quaternion.Euler(26.04f, 0f, 0f);
    }

    void LateUpdate()
    {
        if (playerPos == null) return;

        transform.position = new Vector3(
            playerPos.position.x + offsetX,
            offsetY,
            playerPos.position.z + offsetZ
        );
    }
}