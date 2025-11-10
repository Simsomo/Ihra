using UnityEngine;

public class CarPhysics : MonoBehaviour
{
    public enum DriveType { FWD, RWD, AWD }
    public DriveType driveType = DriveType.AWD;

    [System.Serializable]
    public class WheelProperties
    {
        public GameObject wheelPrefab;
        [HideInInspector] public Transform wheelVisual;
        public Transform wheelObject;
        public int wheelState = 1;
        public Vector3 localPosition;
        public float turnAngle = 30f;
        [HideInInspector] public float lastSuspensionLength;
        [HideInInspector] public float circumference;
        public float maxTorque = 450f;
        public float maxGrip = 10f;
        public float rollingFriction = 1.2f;
        public float suspensionStiffness = 20000f;
        public float suspensionDamping = 500f;
        public float wheelRadius = 0.35f;
    }

    public WheelProperties[] wheels = new WheelProperties[4];
    public float carMass = 400f;
    public float inputSteer;
    public float inputAccel;
    public float inputBrake; // For handbrake and brake input

    private Rigidbody rb;

    public int currentGear = 1;
    public int maxGear = 5;
    public float[] gearRatios = new float[] { 0f, 3.5f, 2.2f, 1.4f, 1.0f, 0.75f };
    public float shiftUpRPM = 5000f;
    public float shiftDownRPM = 2000f;
    private float engineRPM = 0f;

    // Handbrake & reverse variables
    private float brakeHoldTime = 0f;
    public float reverseDelay = 2f; // seconds to hold brake before reversing
    private bool isReversing = false;

    public float steeringTorqueMultiplier = 150f;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        if (!rb)
            rb = gameObject.AddComponent<Rigidbody>();

        rb.mass = carMass;
        rb.drag = 0.8f;
        rb.angularDrag = 2f;
        rb.centerOfMass = new Vector3(0f, -0.4f, 0.6f);

        foreach (WheelProperties w in wheels)
        {
            w.circumference = 2 * Mathf.PI * w.wheelRadius;
            if (w.wheelPrefab != null)
            {
                GameObject instance = Instantiate(w.wheelPrefab, transform);
                instance.transform.localPosition = w.localPosition;
                w.wheelVisual = instance.transform;
            }
        }
    }

    void Update()
    {
        inputSteer = Input.GetAxis("Horizontal");
        inputAccel = Input.GetAxis("Vertical");

        // Use "Jump" as Handbrake/Brake input example (space key)
        inputBrake = Input.GetButton("Jump") ? 1f : 0f;

        // Update brake hold timer
        if (inputBrake > 0.1f)
            brakeHoldTime += Time.deltaTime;
        else
        {
            brakeHoldTime = 0f;
            isReversing = false;
            if (currentGear != 1)
                currentGear = 1;
        }

        // Activate reverse if brake held long enough
        if (brakeHoldTime >= reverseDelay)
            isReversing = true;
    }

    void FixedUpdate()
    {
        float avgWheelRpm = 0f;

        for (int i = 0; i < wheels.Length; i++)
        {
            WheelProperties w = wheels[i];

            Vector3 steerDir = transform.forward;

            // STEERING: front wheels only (index 0 & 1)
            if (i == 0 || i == 1)
            {
                float targetAngle = w.turnAngle * inputSteer;
                steerDir = Quaternion.Euler(0, targetAngle, 0) * transform.forward;
                w.wheelVisual.localRotation = Quaternion.Lerp(w.wheelVisual.localRotation,
                    Quaternion.Euler(0, targetAngle, 0), Time.fixedDeltaTime * 8f);
            }
            else
            {
                steerDir = transform.forward;
            }

            RaycastHit hit;
            Vector3 worldWheelPos = transform.TransformPoint(w.localPosition);
            if (Physics.Raycast(worldWheelPos, -transform.up, out hit, w.wheelRadius + 0.3f))
            {
                float suspensionLength = hit.distance - w.wheelRadius;
                float suspensionForce = (w.suspensionStiffness * (0.2f - suspensionLength))
                    - (w.suspensionDamping * ((suspensionLength - w.lastSuspensionLength) / Time.fixedDeltaTime));
                rb.AddForceAtPosition(transform.up * suspensionForce, hit.point);
                w.lastSuspensionLength = suspensionLength;

                Vector3 wheelVelo = rb.GetPointVelocity(hit.point);
                Vector3 lateralVelo = Vector3.Project(wheelVelo, transform.right);

                float slipThreshold = 0.3f;
                float gripForce;
                if (lateralVelo.magnitude > slipThreshold)
                    gripForce = -lateralVelo.magnitude * w.maxGrip;
                else
                    gripForce = -lateralVelo.magnitude * (w.maxGrip * 3f);

                // Apply stronger lateral force if handbrake is pressed to simulate skidding
                if (inputBrake > 0.1f)
                {
                    gripForce *= 2f; // increase lateral grip force for skidding/sliding
                }

                rb.AddForceAtPosition(transform.right * gripForce, hit.point);

                float wheelAngularVel = Vector3.Project(wheelVelo, steerDir).magnitude / w.circumference * 60f;
                avgWheelRpm += wheelAngularVel;

                engineRPM = wheelAngularVel * gearRatios[currentGear];
                if (!isReversing)
                {
                    if (engineRPM > shiftUpRPM && currentGear < maxGear)
                        currentGear++;
                    else if (engineRPM < shiftDownRPM && currentGear > 1)
                        currentGear--;
                }
                else
                {
                    // Force first gear (reverse)
                    currentGear = 0;
                }

                bool isDriven = false;
                if (driveType == DriveType.AWD)
                    isDriven = true;
                else if (driveType == DriveType.FWD && (i == 0 || i == 1))
                    isDriven = true;
                else if (driveType == DriveType.RWD && (i == 2 || i == 3))
                    isDriven = true;

                float torqueDirection = (isReversing) ? -1f : 1f;
                float engineForce = 0f;
                if (isDriven)
                    engineForce = w.maxTorque * inputAccel * torqueDirection * (isReversing ? 1f : gearRatios[currentGear]) / w.wheelRadius;

                rb.AddForceAtPosition(steerDir * engineForce, hit.point);

                float rollFrictionForce = -Vector3.Project(wheelVelo, steerDir).magnitude * w.rollingFriction;
                if (rb.velocity.magnitude < 0.5f)
                    rollFrictionForce *= 4f;
                rb.AddForceAtPosition(steerDir * rollFrictionForce, hit.point);
            }
        }
        avgWheelRpm /= wheels.Length;
        engineRPM = avgWheelRpm * gearRatios[Mathf.Clamp(currentGear, 1, maxGear)];

        // Steering rotation
        float steerTorque = inputSteer * steeringTorqueMultiplier;
        rb.AddTorque(transform.up * steerTorque);
    }

    public float GetEngineRPM()
    {
        return engineRPM;
    }
}
