using UnityEngine;

public class Camera : MonoBehaviour
{
    public Transform player;

    public Vector3 offset = new Vector3(0f, 5f, -10f);
    public float smoothSpeed = 50f;

    void LateUpdate()
    {
        if (player == null) return;

        Vector3 desiredPosition = player.position + offset;
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime);

        transform.position = smoothedPosition;

        transform.LookAt(player);
    }
}