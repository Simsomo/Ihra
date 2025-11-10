using UnityEngine;

public class ArcadeCarCamera : MonoBehaviour
{
    public Transform target; // Car
    private Vector3 smoothPosition;

    public Vector3 offset = new Vector3(0, 3, -7);
    public float positionSmooth = 0.2f; // Use lower value for more smoothness
    public float rotationSmooth = 12f;

    void Start()
    {
        if (target != null)
            smoothPosition = target.TransformPoint(offset);
    }

    void LateUpdate()
    {
        if (!target) return;

        // Calculate desired anchor
        Vector3 desiredPosition = target.TransformPoint(offset);

        // Use SmoothDamp for more stable interpolation
        smoothPosition = Vector3.SmoothDamp(smoothPosition, desiredPosition, ref velocity, positionSmooth);

        transform.position = smoothPosition;

        // Smooth rotation
        Vector3 lookTarget = target.position + target.up * 1.5f;
        Quaternion desiredRotation = Quaternion.LookRotation(lookTarget - transform.position, Vector3.up);
        transform.rotation = Quaternion.Slerp(transform.rotation, desiredRotation, rotationSmooth * Time.deltaTime);
    }

    private Vector3 velocity = Vector3.zero;
}
