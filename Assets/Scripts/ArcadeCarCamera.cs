using UnityEngine;

public class ArcadeCarCamera : MonoBehaviour
{
    public Transform target;

    public Vector3 offset = new Vector3(0, 3.5f, -6f);
    public float positionSmooth = 10f;
    public float rotationSmooth = 4f;
    public float maxDistance = 2f;

    [Header("Arcade Feel")]
    public float tiltAmount = 3f;
    public float fovDefault = 70f;
    public float fovSpeedEffect = 85f;
    public float fovSmooth = 4f;
    public float speedFovThreshold = 20f;

    [Header("Slide Handling")]
    [Range(0f, 1f)]
    public float velocityBlend = 0.5f; // 0 = pure car forward, 1 = pure velocity direction

    private Camera cam;
    private Rigidbody carRb;
    private float currentTilt = 0f;
    private Vector3 smoothLookDirection;

    void Start()
    {
        cam = GetComponent<Camera>();
        if (target != null)
        {
            transform.position = target.TransformPoint(offset);
            transform.rotation = target.rotation;
            carRb = target.GetComponent<Rigidbody>();
            smoothLookDirection = target.forward;
        }
    }

    void LateUpdate()
    {
        if (!target) return;

        // --- Position ---
        Vector3 desiredPosition = target.TransformPoint(offset);
        Vector3 smoothed = Vector3.Lerp(transform.position, desiredPosition, positionSmooth * Time.deltaTime);

        if (Vector3.Distance(smoothed, desiredPosition) > maxDistance)
            smoothed = desiredPosition + (smoothed - desiredPosition).normalized * maxDistance;

        transform.position = smoothed;

        // --- Blend between car forward and velocity direction ---
        Vector3 carForward = target.forward;
        Vector3 velocityDir = carRb != null && carRb.velocity.magnitude > 1f
            ? carRb.velocity.normalized
            : carForward;

        // Smoothly blend so slides don't cause snapping
        Vector3 blendedDir = Vector3.Slerp(carForward, velocityDir, velocityBlend).normalized;
        smoothLookDirection = Vector3.Slerp(smoothLookDirection, blendedDir, rotationSmooth * Time.deltaTime);

        Vector3 lookTarget = target.position + smoothLookDirection * 2f;
        Quaternion desiredRotation = Quaternion.LookRotation(lookTarget - transform.position, Vector3.up);
        transform.rotation = Quaternion.Slerp(transform.rotation, desiredRotation, rotationSmooth * Time.deltaTime);

        // --- Tilt into turns ---
        float steerInput = 0f;
        if (carRb != null)
        {
            Vector3 localAngularVel = target.InverseTransformDirection(carRb.angularVelocity);
            steerInput = localAngularVel.y;
        }
        currentTilt = Mathf.Lerp(currentTilt, -steerInput * tiltAmount, 6f * Time.deltaTime);
        transform.rotation *= Quaternion.Euler(0f, 0f, currentTilt);

        // --- Speed FOV ---
        if (cam != null && carRb != null)
        {
            float speed = carRb.velocity.magnitude;
            float targetFov = speed > speedFovThreshold ? fovSpeedEffect : fovDefault;
            cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, targetFov, fovSmooth * Time.deltaTime);
        }
    }
}
