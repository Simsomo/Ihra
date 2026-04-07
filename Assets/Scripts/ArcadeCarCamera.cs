using UnityEngine;

public class ArcadeCarCamera : MonoBehaviour
{
    public Transform target;

    // Odsadenie kamery od auta
    public Vector3 offset = new Vector3(0, 3.5f, -6f);

    // R˝chlosù sledovania pozÌcie a rot·cie
    public float positionSmooth = 18f;
    public float rotationSmooth = 10f;

    // Maxim·lna vzdialenosù kamery od cieæovej pozÌcie
    public float maxDistance = 0.8f;

    [Header("Arcade Feel")]
    // N·klon kamery do zat·Ëky
    public float tiltAmount = 6f;
    public float fovDefault = 70f;
    public float fovSpeedEffect = 88f;
    // R˝chlosù zmeny FOV ó vyööie = okamûitejöÌ efekt
    public float fovSmooth = 10f;
    public float speedFovThreshold = 20f;

    [Header("Slide Handling")]
    // 0 = kamera sleduje predok auta, 1 = sleduje smer driftu
    [Range(0f, 1f)]
    public float velocityBlend = 0.25f;

    private Camera cam;
    private Rigidbody carRb;
    private float currentTilt = 0f;
    private Vector3 smoothLookDirection;
    private Vector3 positionVelocity; // pre spring efekt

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

        // --- PozÌcia: r˝chle sledovanie s obmedzenou vzdialenosùou ---
        Vector3 desiredPosition = target.TransformPoint(offset);

        // SmoothDamp d·va "pruûinov˝" pocit bez oneskorenia
        Vector3 smoothed = Vector3.SmoothDamp(
            transform.position,
            desiredPosition,
            ref positionVelocity,
            1f / positionSmooth
        );

        // Tvrd˝ limit vzdialenosti ó kamera sa neodtrhne od auta
        if (Vector3.Distance(smoothed, desiredPosition) > maxDistance)
            smoothed = desiredPosition + (smoothed - desiredPosition).normalized * maxDistance;

        transform.position = smoothed;

        // --- Blend: smer predku auta vs. smer pohybu (drift) ---
        Vector3 carForward = target.forward;
        Vector3 velocityDir = carRb != null && carRb.velocity.magnitude > 1f
            ? carRb.velocity.normalized
            : carForward;

        // NÌzky velocityBlend = kamera reaguje na volant, nie na drift
        Vector3 blendedDir = Vector3.Slerp(carForward, velocityDir, velocityBlend).normalized;

        // R˝chla rot·cia pohæadu ó ûiadne oneskorovanie
        smoothLookDirection = Vector3.Slerp(
            smoothLookDirection,
            blendedDir,
            rotationSmooth * Time.deltaTime
        );

        Vector3 lookTarget = target.position + smoothLookDirection * 2f;
        Quaternion desiredRotation = Quaternion.LookRotation(lookTarget - transform.position, Vector3.up);
        transform.rotation = Quaternion.Slerp(transform.rotation, desiredRotation, rotationSmooth * Time.deltaTime);

        // --- N·klon do zat·Ëky podæa uhlovej r˝chlosti auta ---
        float steerInput = 0f;
        if (carRb != null)
        {
            Vector3 localAngularVel = target.InverseTransformDirection(carRb.angularVelocity);
            steerInput = localAngularVel.y;
        }

        // R˝chly n·klon ó reaguje takmer okamûite
        currentTilt = Mathf.Lerp(currentTilt, -steerInput * tiltAmount, 14f * Time.deltaTime);
        transform.rotation *= Quaternion.Euler(0f, 0f, currentTilt);

        // --- FOV efekt pri vyööej r˝chlosti ---
        if (cam != null && carRb != null)
        {
            float speed = carRb.velocity.magnitude;
            float targetFov = speed > speedFovThreshold ? fovSpeedEffect : fovDefault;

            // R˝chla reakcia FOV ó nie pomal˝ prechod
            cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, targetFov, fovSmooth * Time.deltaTime);
        }
    }
}