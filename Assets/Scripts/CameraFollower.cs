using UnityEngine;

/// <summary>
/// CameraFollower: Camera theo dõi Kị sĩ với smooth lerp
/// </summary>
public class CameraFollower : MonoBehaviour
{
    [Header("Target")]
    public Transform target;

    [Header("Settings")]
    public float smoothSpeed = 5f;
    public Vector3 offsetZ = new Vector3(0, 0, -10f);

    private void LateUpdate()
    {
        if (target == null)
            return;

        Vector3 desiredPosition = target.position + offsetZ;
        transform.position = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime);
    }
}
