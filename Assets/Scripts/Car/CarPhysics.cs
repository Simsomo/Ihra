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
    public float inputHandbrake;

    private Rigidbody rb;

    public int currentGear = 1;
    public int maxGear = 5;
    public float[] gearRatios = new float[] { 0f, 3.5f, 2.2f, 1.4f, 1.0f, 0.75f };
    public float shiftUpRPM = 7000f;
    public float shiftDownRPM = 2000f;
    public float idleRPM = 800f;
    private float engineRPM = 0f;

    public float wheelbase = 2.5f;
    public float trackWidth = 1.5f;

    [Header("Handbrake Settings")]
    public float handbrakeGripReduction = 0.3f;
    public float handbrakeBrakingForce = 3000f;
    public float handbrakeSlideAssist = 800f;

    [Header("Direction Change Settings")]
    public float gearShiftDelay = 0.5f;
    public float minSpeedForDirectionChange = 0.5f;

    [Header("Engine Startup")]
    public float startupDuration = 2f;
    private bool engineStarted = false;
    private float startupTimer = 0f;

    private float gearShiftTimer = 0f;
    private bool isShifting = false;
    private int previousGearDirection = 1;
    private float actualAccelInput = 0f;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        if (!rb)
            rb = gameObject.AddComponent<Rigidbody>();

        rb.mass = carMass;
        rb.drag = 0.8f;
        rb.angularDrag = 2f;
        rb.centerOfMass = new Vector3(0f, -0.4f, 0.6f);

        // Engine starts off
        engineStarted = false;
        startupTimer = startupDuration;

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
        HandleQuit(); // Escape -> quit [web:99][web:103]

        inputSteer = Input.GetAxis("Horizontal");
        inputAccel = Input.GetAxis("Vertical");
        inputHandbrake = Input.GetButton("Jump") ? 1f : 0f;

        HandleEngineStartup();
        HandleGearShifting();
    }

    void HandleQuit()
    {
        if (Input.GetKeyDown(KeyCode.Escape)) // [web:99]
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false; // exits Play Mode [web:103]
#else
            Application.Quit(); // quits built game [web:99]
#endif
        }
    }

    void HandleEngineStartup()
    {
        if (!engineStarted)
        {
            startupTimer -= Time.deltaTime;
            if (startupTimer <= 0f)
            {
                engineStarted = true;
            }
        }
    }

    void HandleGearShifting()
    {
        int desiredGearDirection = 0;
        if (inputAccel > 0.1f)
            desiredGearDirection = 1;
        else if (inputAccel < -0.1f)
            desiredGearDirection = -1;

        if (desiredGearDirection != 0 && desiredGearDirection != previousGearDirection && !isShifting)
        {
            if (rb.velocity.magnitude < minSpeedForDirectionChange)
            {
                isShifting = true;
                gearShiftTimer = 0f;
                actualAccelInput = 0f;
            }
            else
            {
                actualAccelInput = 0f;
            }
        }
        else if (desiredGearDirection == previousGearDirection || desiredGearDirection == 0)
        {
            if (!isShifting)
                actualAccelInput = inputAccel;
        }

        if (isShifting)
        {
            gearShiftTimer += Time.deltaTime;
            actualAccelInput = 0f;

            // Visual/audio feedback - RPM drop during shift
            if (gearShiftTimer > gearShiftDelay * 0.3f && gearShiftTimer < gearShiftDelay * 0.7f)
            {
                engineRPM = Mathf.Lerp(engineRPM, shiftDownRPM, Time.deltaTime * 5f);
            }

            if (gearShiftTimer >= gearShiftDelay)
            {
                isShifting = false;
                previousGearDirection = desiredGearDirection;
                actualAccelInput = inputAccel;
            }
        }

        if (desiredGearDirection != 0 && !isShifting)
            previousGearDirection = desiredGearDirection;
    }

    void FixedUpdate()
    {
        float avgWheelRpm = 0f;
        float frontSteerAngle = 0f;
        float totalWheelSpeed = 0f;

        for (int i = 0; i < wheels.Length; i++)
        {
            WheelProperties w = wheels[i];

            Vector3 wheelForceDir = transform.forward;

            if (i == 0 || i == 1) // Front wheels
            {
                frontSteerAngle = w.turnAngle * inputSteer;
                wheelForceDir = Quaternion.Euler(0, frontSteerAngle, 0) * transform.forward;

                if (w.wheelVisual != null)
                {
                    w.wheelVisual.localRotation = Quaternion.Lerp(w.wheelVisual.localRotation,
                    Quaternion.Euler(0, frontSteerAngle, 0), Time.fixedDeltaTime * 8f);
                }
            }

            RaycastHit hit;
            Vector3 worldWheelPos = transform.TransformPoint(w.localPosition);

            if (Physics.Raycast(worldWheelPos, -transform.up, out hit, w.wheelRadius + 0.3f))
            {
                // === SUSPENSION ===
                float suspensionLength = hit.distance - w.wheelRadius;
                float suspensionForce = (w.suspensionStiffness * (0.2f - suspensionLength))
                - (w.suspensionDamping * ((suspensionLength - w.lastSuspensionLength) / Time.fixedDeltaTime));
                rb.AddForceAtPosition(transform.up * suspensionForce, hit.point);
                w.lastSuspensionLength = suspensionLength;

                // === LATERAL GRIP ===
                Vector3 wheelVelo = rb.GetPointVelocity(hit.point);
                Vector3 lateralVelo = Vector3.Project(wheelVelo, transform.right);

                float slipThreshold = 0.3f;
                float gripForce;
                if (lateralVelo.magnitude > slipThreshold)
                    gripForce = -lateralVelo.magnitude * w.maxGrip;
                else
                    gripForce = -lateralVelo.magnitude * (w.maxGrip * 3f);

                // Handbrake affects rear wheels only
                bool handbrakeActive = (inputHandbrake > 0.1f && (i == 2 || i == 3));
                if (handbrakeActive)
                {
                    gripForce *= handbrakeGripReduction;
                }

                rb.AddForceAtPosition(transform.right * gripForce, hit.point);

                // === HANDBRAKE SLIDE ASSIST (rear wheels only) ===
                if (handbrakeActive && Mathf.Abs(inputSteer) > 0.1f)
                {
                    Vector3 lateralDir = Vector3.Project(wheelVelo, transform.right).normalized;
                    float slideDirection = -Mathf.Sign(inputSteer);
                    float currentSlideDir = Vector3.Dot(lateralDir, transform.right);
                    rb.AddForceAtPosition(transform.right * slideDirection * handbrakeSlideAssist, hit.point);
                }

                // === RPM CALCULATION ===
                Vector3 forwardVelo = Vector3.Project(wheelVelo, wheelForceDir);
                float wheelLinearSpeed = forwardVelo.magnitude;
                float wheelAngularVel = wheelLinearSpeed / w.wheelRadius;
                float wheelRpm = (wheelAngularVel * Mathf.Rad2Deg) / 6f;

                avgWheelRpm += wheelRpm;
                totalWheelSpeed += wheelLinearSpeed;

                // Gear shifting
                engineRPM = wheelRpm * gearRatios[currentGear];

                if (currentGear > 0 && !isShifting && engineStarted)
                {
                    if (engineRPM > shiftUpRPM && currentGear < maxGear)
                        currentGear++;
                    else if (engineRPM < shiftDownRPM && currentGear > 1)
                        currentGear--;
                }

                // === DRIVE TYPE CHECK ===
                bool isDriven = false;
                if (driveType == DriveType.AWD)
                    isDriven = true;
                else if (driveType == DriveType.FWD && (i == 0 || i == 1))
                    isDriven = true;
                else if (driveType == DriveType.RWD && (i == 2 || i == 3))
                    isDriven = true;

                // === ENGINE FORCE (WITH UPSHIFT TORQUE CUT) ===
                float engineForce = 0f;

                // NO MOVEMENT DURING STARTUP
                if (!engineStarted)
                {
                    engineForce = 0f;
                }
                // UPSHIFT TORQUE CUT - No acceleration during gear changes
                else if (isDriven && !handbrakeActive && !isShifting)
                {
                    engineForce = w.maxTorque * actualAccelInput * gearRatios[currentGear] / w.wheelRadius;

                    if (driveType == DriveType.RWD && Mathf.Abs(inputSteer) > 0.01f)
                    {
                        float turnRadius = wheelbase / Mathf.Tan(Mathf.Abs(frontSteerAngle) * Mathf.Deg2Rad);
                        bool isLeftWheel = (i == 2);
                        float innerWheelRadius = turnRadius - (trackWidth / 2f);
                        float outerWheelRadius = turnRadius + (trackWidth / 2f);

                        if ((inputSteer > 0 && isLeftWheel) || (inputSteer < 0 && !isLeftWheel))
                            engineForce *= innerWheelRadius / turnRadius;
                        else
                            engineForce *= outerWheelRadius / turnRadius;
                    }
                }
                // DURING SHIFTING: ZERO ENGINE FORCE (realistic torque cut)
                else if (isShifting)
                {
                    engineForce = 0f; // Complete power cut during shifts
                }

                rb.AddForceAtPosition(wheelForceDir * engineForce, hit.point);

                // === HANDBRAKE BRAKING ===
                if (handbrakeActive)
                {
                    rb.AddForceAtPosition(-forwardVelo.normalized * handbrakeBrakingForce * Time.fixedDeltaTime, hit.point);
                }

                // === ROLLING FRICTION ===
                float rollFrictionForce = -wheelLinearSpeed * w.rollingFriction;
                if (rb.velocity.magnitude < 0.5f)
                    rollFrictionForce *= 4f;
                rb.AddForceAtPosition(wheelForceDir * rollFrictionForce, hit.point);
            }
        }

        // FINAL ENGINE RPM CALCULATION
        float avgWheelSpeed = totalWheelSpeed / wheels.Length;
        engineRPM = engineStarted ?
        (avgWheelSpeed / wheels[0].wheelRadius) * gearRatios[Mathf.Clamp(currentGear, 1, maxGear)] * 9.549f :
        idleRPM;
    }

    public float GetEngineRPM()
    {
        return engineRPM;
    }

    public bool IsEngineStarted()
    {
        return engineStarted;
    }

    public bool IsShifting()
    {
        return isShifting;
    }

    public float GetShiftProgress()
    {
        return isShifting ? (gearShiftTimer / gearShiftDelay) : 1f;
    }
}
