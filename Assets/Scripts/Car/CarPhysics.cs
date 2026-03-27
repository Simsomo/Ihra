using UnityEngine;

public class CarPhysics : MonoBehaviour
{
    public enum DriveType { FWD, RWD, AWD }
    public DriveType driveType = DriveType.AWD;

    [System.Serializable]
    public class WheelData
    {
        [Header("Visual")]
        public GameObject wheelPrefab;
        [HideInInspector] public Transform wheelVisual;
        public Vector3 localPosition;
        public bool isFront = false;

        [Header("Steering")]
        public float maxSteerAngle = 28f;

        [Header("Suspension")]
        public float restLength = 0.35f;
        public float travelUp = 0.15f;
        public float travelDown = 0.20f;
        public float stiffness = 22000f;
        public float damping = 1800f;

        [Header("Wheel")]
        public float radius = 0.33f;
        public float mass = 12f;

        [Header("Friction")]
        public float slipPeak = 0.12f;
        public float lateralGrip = 1.0f;

        [HideInInspector] public float prevSpringLength = 0f;
        [HideInInspector] public float spinAngle = 0f;
        [HideInInspector] public float angularVelocity = 0f;
        [HideInInspector] public bool isGrounded = false;
        [HideInInspector] public float normalForce = 0f;

        // FIX (perf): cache raycast results so ProcessWheel, ApplyLateralFriction
        // and UpdateWheelVisuals all share one raycast per wheel per frame
        [HideInInspector] public RaycastHit cachedHit;
        [HideInInspector] public bool hitValid = false;
        [HideInInspector] public float cachedSpringLen = 0f;
    }

    [Header("Wheels")]
    public WheelData[] wheels = new WheelData[4];

    [Header("Body")]
    public float carMass = 420f;
    public float wheelbase = 2.5f;
    public float trackWidth = 1.55f;

    [Header("Engine")]
    public float maxTorque = 620f;
    public float peakTorqueRPM = 5500f;
    public float idleRPM = 850f;
    public float maxRPM = 9000f;
    public float engineInertia = 0.25f;
    [Range(0.05f, 2f)]
    public float enginePowerScale = 1.2f;

    [Header("Gearbox")]
    public float[] gearRatios = { 0f, 3.8f, 2.5f, 1.6f, 1.1f, 0.80f };
    public float finalDrive = 3.8f;
    public float shiftUpRPM = 5500f;
    public float shiftDownRPM = 1800f;
    public float shiftDelay = 0.20f;
    public int currentGear = 1;

    [Header("Braking")]
    public float brakeTorque = 2800f;
    public float handbrakeTorque = 4000f;

    [Header("Steering")]
    public float steerInSpeed = 5f;
    public float steerOutSpeed = 9f;
    public AnimationCurve steerVsSpeed = AnimationCurve.EaseInOut(0f, 1f, 35f, 0.22f);
    public float yawAssistTorque = 32f;
    public float yawDamping = 12f;

    [Header("Lateral Grip")]
    [Range(0f, 1f)]
    public float sideFriction = 0.30f;
    public float rearGripBoost = 1.10f;
    public float lowSpeedGripReduction = 0.75f;
    public float lowSpeedThreshold = 4f;
    public float handbrakeGripMultiplier = 0.20f;

    [Header("Spin Grip Reduction")]
    public float spinYawThreshold = 1.2f;
    public float spinYawMax = 3.5f;
    public float spinGripMin = 0.25f;

    [Header("AWD Torque Split")]
    [Range(0f, 1f)]
    public float rearTorqueBias = 0.50f;

    [Header("Limits")]
    public float maxSpeed = 40f;
    public float extraLinearDrag = 0.20f;

    [Header("Drift Drag")]
    public float driftDrag = 3.5f;
    public float driftDragMinSpd = 2.0f;

    [Header("Engine Startup")]
    public float startupDuration = 0.4f;

    [HideInInspector] public float inputSteer;
    [HideInInspector] public float inputAccel;
    [HideInInspector] public bool inputHandbrake;
    [HideInInspector] public bool inputBrake;

    private Rigidbody rb;
    private float engineRPM = 0f;
    private float steerSmoothed = 0f;
    private bool engineStarted = false;
    private float startupTimer = 0f;
    private bool isShifting = false;
    private float shiftTimer = 0f;
    private float shiftThrottle = 1f;
    private float shiftCooldown = 0f;
    private int prevGearDir = 1;
    private float actualAccel = 0f;
    private float minDirSpeed = 0.5f;

    // ─────────────────────────────────────────────────────
    //  LIFECYCLE
    // ─────────────────────────────────────────────────────

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        if (!rb) rb = gameObject.AddComponent<Rigidbody>();

        rb.mass = carMass;
        rb.drag = 0.12f + extraLinearDrag;
        rb.angularDrag = 3.0f;
        rb.centerOfMass = new Vector3(0f, -0.42f, 0.55f);

        startupTimer = startupDuration;

        float[] defaultGrip = { 0.95f, 0.95f, 1.05f, 1.05f };
        for (int i = 0; i < wheels.Length; i++)
            if (wheels[i].lateralGrip == 0f)
                wheels[i].lateralGrip = defaultGrip[i];

        for (int i = 0; i < wheels.Length; i++)
        {
            var w = wheels[i];
            w.prevSpringLength = w.restLength;
            w.cachedSpringLen = w.restLength;

            if (w.wheelPrefab != null)
            {
                GameObject go = Instantiate(w.wheelPrefab, transform);
                go.transform.localPosition = w.localPosition;
                go.transform.localRotation = Quaternion.identity;
                w.wheelVisual = go.transform;
            }
            else Debug.LogWarning($"CarPhysics: wheel [{i}] has no prefab assigned.");
        }
    }

    void Update()
    {
        inputSteer = Input.GetAxis("Horizontal");
        inputAccel = Input.GetAxis("Vertical");
        inputHandbrake = Input.GetButton("Jump");
        inputBrake = Input.GetKey(KeyCode.Space) && !inputHandbrake;

        float steerSpeed = Mathf.Abs(inputSteer) > Mathf.Abs(steerSmoothed)
                           ? steerInSpeed : steerOutSpeed;
        steerSmoothed = Mathf.MoveTowards(steerSmoothed, inputSteer, steerSpeed * Time.deltaTime);

        HandleStartup();
        UpdateWheelVisuals();
    }

    void FixedUpdate()
    {
        // FIX (perf): run one raycast per wheel up front; store results on WheelData
        // so ProcessWheel, ApplyLateralFriction, and UpdateWheelVisuals all reuse them
        CacheWheelRaycasts();

        HandleGears();

        for (int i = 0; i < wheels.Length; i++)
            ProcessWheel(i);

        ApplyArcadeSteering();
        ApplyLateralFriction();
        ApplyDriftDrag();

        rb.velocity = Vector3.ClampMagnitude(rb.velocity, maxSpeed);

        UpdateRPM();
    }

    // ─────────────────────────────────────────────────────
    //  RAYCAST CACHE
    // ─────────────────────────────────────────────────────

    // FIX (perf): single raycast per wheel per FixedUpdate frame, shared across all methods
    void CacheWheelRaycasts()
    {
        int mask = ~LayerMask.GetMask("Car");
        for (int i = 0; i < wheels.Length; i++)
        {
            var w = wheels[i];
            Vector3 worldPos = transform.TransformPoint(w.localPosition);
            float rayLen = w.restLength + w.travelDown + w.radius;

            w.hitValid = Physics.Raycast(worldPos, -transform.up, out w.cachedHit, rayLen, mask);

            if (w.hitValid)
                w.cachedSpringLen = Mathf.Clamp(
                    w.cachedHit.distance - w.radius,
                    w.restLength - w.travelUp,
                    w.restLength + w.travelDown);
        }
    }

    // ─────────────────────────────────────────────────────
    //  STARTUP & GEARS
    // ─────────────────────────────────────────────────────

    void HandleStartup()
    {
        if (engineStarted) return;
        startupTimer -= Time.deltaTime;
        if (startupTimer <= 0f) engineStarted = true;
    }

    void HandleGears()
    {
        if (shiftCooldown > 0f) shiftCooldown -= Time.fixedDeltaTime;

        int desiredDir = inputAccel > 0.1f ? 1 : inputAccel < -0.1f ? -1 : 0;

        // FIX (bug): track whether this frame is a blocked direction change so the
        // final prevGearDir update at the bottom cannot immediately undo the block.
        // Previously: block ran, then last line set prevGearDir = desiredDir, so on
        // the very next frame desiredDir == prevGearDir and actualAccel got set to
        // inputAccel — bypassing the direction-change protection entirely.
        bool directionChangeBlocked = false;

        if (desiredDir != 0 && desiredDir != prevGearDir && !isShifting)
        {
            directionChangeBlocked = true;
            if (rb.velocity.magnitude < minDirSpeed)
            {
                isShifting = true;
                shiftTimer = 0f;
            }
            actualAccel = 0f;
        }
        else if (!isShifting && (desiredDir == prevGearDir || desiredDir == 0))
        {
            actualAccel = desiredDir != 0 ? inputAccel : 0f;
        }

        if (isShifting)
        {
            shiftTimer += Time.fixedDeltaTime;

            float progress = Mathf.Clamp01(shiftTimer / shiftDelay);
            shiftThrottle = progress < 0.5f
                ? Mathf.Lerp(1f, 0f, progress / 0.5f)
                : Mathf.Lerp(0f, 1f, (progress - 0.5f) / 0.5f);

            if (shiftTimer >= shiftDelay)
            {
                isShifting = false;
                shiftThrottle = 1f;
                shiftCooldown = shiftDelay * 1.5f;
                prevGearDir = desiredDir != 0 ? desiredDir : prevGearDir;
                actualAccel = desiredDir != 0 ? inputAccel : 0f;
                directionChangeBlocked = false;
            }
        }
        else
        {
            shiftThrottle = 1f;
        }

        // FIX (bug): only update prevGearDir if this frame was NOT a blocked direction change
        if (desiredDir != 0 && !isShifting && !directionChangeBlocked)
            prevGearDir = desiredDir;

        if (!engineStarted) return;

        currentGear = Mathf.Clamp(currentGear, 1, gearRatios.Length - 1);

        if (!isShifting && shiftCooldown <= 0f)
        {
            if (Mathf.Abs(actualAccel) > 0.05f &&
                engineRPM > shiftUpRPM &&
                currentGear < gearRatios.Length - 1)
            {
                currentGear++;
                isShifting = true;
                shiftTimer = 0f;
                shiftThrottle = 1f;
            }
            else if (engineRPM < shiftDownRPM && currentGear > 1)
            {
                currentGear--;
                isShifting = true;
                shiftTimer = 0f;
                shiftThrottle = 1f;
            }
        }
    }

    // ─────────────────────────────────────────────────────
    //  PER-WHEEL RAYCAST PHYSICS
    // ─────────────────────────────────────────────────────

    void ProcessWheel(int i)
    {
        var w = wheels[i];
        bool isRear = (i == 2 || i == 3);
        w.isGrounded = false;
        w.normalForce = 0f;

        // FIX (perf): use cached raycast result instead of firing a new one
        if (!w.hitValid) return;

        w.isGrounded = true;

        // ── Suspension ──────────────────────────────────
        float springLength = w.cachedSpringLen;
        float springVel = (springLength - w.prevSpringLength) / Time.fixedDeltaTime;
        w.prevSpringLength = springLength;

        float suspForce = (w.stiffness * (w.restLength - springLength))
                          - (w.damping * springVel);
        w.normalForce = Mathf.Max(0f, suspForce);

        rb.AddForceAtPosition(transform.up * suspForce, w.cachedHit.point);

        // ── Longitudinal drive ───────────────────────────
        Vector3 wheelVel = rb.GetPointVelocity(w.cachedHit.point);
        float forwardSpeed = Vector3.Dot(wheelVel, transform.forward);
        float wheelSurfSpd = w.angularVelocity * w.radius;

        float staticWheelLoad = (carMass * 9.81f) / wheels.Length;
        float forceLimit = Mathf.Max(staticWheelLoad, w.normalForce);

        if (engineStarted && IsWheelDriven(i) && Mathf.Abs(actualAccel) > 0.01f)
        {
            float eTorque = GetEngineTorque(engineRPM) * actualAccel
                            * gearRatios[currentGear] * finalDrive * shiftThrottle;

            if (driveType == DriveType.AWD)
                eTorque *= isRear ? rearTorqueBias * 2f : (1f - rearTorqueBias) * 2f;

            float driveForce = (eTorque / Mathf.Max(w.radius, 0.001f)) * enginePowerScale;
            driveForce = Mathf.Clamp(driveForce, -forceLimit, forceLimit);

            rb.AddForceAtPosition(transform.forward * driveForce, w.cachedHit.point);

            float traction = ComputeLongTraction(wheelSurfSpd, forwardSpeed, w.slipPeak);
            float torqueFeedback = eTorque * (1f - Mathf.Abs(traction));
            w.angularVelocity += (torqueFeedback / w.mass) * Time.fixedDeltaTime;
        }
        else
        {
            float engineBrake = Mathf.Lerp(30f, 80f,
                Mathf.InverseLerp(1, gearRatios.Length - 1, currentGear));
            w.angularVelocity = Mathf.MoveTowards(
                w.angularVelocity, 0f, engineBrake * Time.fixedDeltaTime);
        }

        if (inputBrake)
        {
            float bf = Mathf.Min(brakeTorque,
                Mathf.Abs(w.angularVelocity) * w.mass / Time.fixedDeltaTime);
            rb.AddForceAtPosition(
                -transform.forward * Mathf.Sign(forwardSpeed) * bf * enginePowerScale,
                w.cachedHit.point);
            w.angularVelocity = Mathf.MoveTowards(w.angularVelocity, 0f,
                (brakeTorque / w.mass) * Time.fixedDeltaTime);
        }

        if (inputHandbrake && isRear)
        {
            rb.AddForceAtPosition(
                -transform.forward * Mathf.Sign(forwardSpeed) * handbrakeTorque * enginePowerScale,
                w.cachedHit.point);
            w.angularVelocity = Mathf.MoveTowards(w.angularVelocity, 0f,
                (handbrakeTorque / w.mass) * Time.fixedDeltaTime);
        }

        w.angularVelocity = Mathf.Clamp(w.angularVelocity, -300f, 300f);
    }

    // ─────────────────────────────────────────────────────
    //  STEERING & LATERAL FORCES
    // ─────────────────────────────────────────────────────

    void ApplyArcadeSteering()
    {
        float speed = rb.velocity.magnitude;
        float factor = steerVsSpeed.Evaluate(speed);
        float dir = Mathf.Sign(Vector3.Dot(rb.velocity, transform.forward));
        if (Mathf.Abs(dir) < 0.01f) dir = 1f;

        rb.AddTorque(
            Vector3.up * (steerSmoothed * factor * yawAssistTorque * dir),
            ForceMode.Acceleration);

        float yawRate = Vector3.Dot(rb.angularVelocity, Vector3.up);
        rb.AddTorque(Vector3.up * (-yawRate * yawDamping), ForceMode.Acceleration);
    }

    void ApplyLateralFriction()
    {
        Vector3 v = rb.velocity;
        Vector3 right = transform.right;
        float speed = v.magnitude;
        float sideSpeed = Vector3.Dot(v, right);

        float yawRate = Mathf.Abs(Vector3.Dot(rb.angularVelocity, Vector3.up));
        float spinFactor = Mathf.InverseLerp(spinYawThreshold, spinYawMax, yawRate);
        float spinGripMult = Mathf.Lerp(1f, spinGripMin, spinFactor);

        // FIX (bug): divide correction by grounded wheel count, not total wheel count.
        // When rear wheels are airborne the old code under-applied lateral friction by
        // up to 50%, causing unexpected sideways slip over bumps.
        int groundedCount = 0;
        foreach (var w in wheels) if (w.isGrounded) groundedCount++;
        if (groundedCount == 0) return;

        for (int i = 0; i < wheels.Length; i++)
        {
            var w = wheels[i];
            bool isFront = (i == 0 || i == 1);
            bool isRear = (i == 2 || i == 3);

            if (!w.isGrounded) continue;

            float grip = sideFriction * w.lateralGrip;
            if (isRear) grip *= rearGripBoost;

            if (speed < lowSpeedThreshold)
                grip *= Mathf.Lerp(lowSpeedGripReduction, 1f, speed / lowSpeedThreshold);

            if (inputHandbrake && isRear)
                grip *= handbrakeGripMultiplier;

            if (isFront)
            {
                float s01 = Mathf.Clamp01(Mathf.Abs(steerSmoothed));
                grip *= Mathf.Lerp(1f, 0.55f, s01);
            }

            grip *= Mathf.Lerp(1f, 0.6f, Mathf.InverseLerp(8f, 35f, speed));
            if (isRear) grip *= spinGripMult;

            float desired = Mathf.Lerp(sideSpeed, 0f, grip);
            float delta = (desired - sideSpeed) / groundedCount; // FIX: use groundedCount

            // FIX (perf): reuse cached hit point instead of firing another raycast
            if (w.hitValid)
                rb.AddForceAtPosition(right * (delta / Time.fixedDeltaTime),
                                      w.cachedHit.point, ForceMode.Acceleration);
            else
                rb.AddForce(right * (delta / Time.fixedDeltaTime), ForceMode.Acceleration);
        }
    }

    void ApplyDriftDrag()
    {
        Vector3 v = rb.velocity;
        float spd = v.magnitude;
        if (spd < driftDragMinSpd) return;

        float side = Mathf.Abs(Vector3.Dot(v, transform.right));
        float fwd = Mathf.Abs(Vector3.Dot(v, transform.forward));
        float slip01 = Mathf.Clamp01(side / (fwd + 0.1f));

        rb.AddForce(-v.normalized * driftDrag * slip01, ForceMode.Acceleration);
    }

    // ─────────────────────────────────────────────────────
    //  WHEEL VISUALS
    // ─────────────────────────────────────────────────────

    void UpdateWheelVisuals()
    {
        for (int i = 0; i < wheels.Length; i++)
        {
            var w = wheels[i];
            if (w.wheelVisual == null) continue;

            bool isFront = (i == 0 || i == 1);

            w.spinAngle += w.angularVelocity * Mathf.Rad2Deg * Time.deltaTime;
            w.spinAngle %= 360f;

            float steerAngle = isFront ? w.maxSteerAngle * steerSmoothed : 0f;

            // FIX (perf): reuse cachedSpringLen from FixedUpdate where available.
            // Update() runs after FixedUpdate so the cached value is current.
            float springLen = w.hitValid ? w.cachedSpringLen : w.restLength;

            Vector3 targetLocalPos = w.localPosition;
            targetLocalPos.y -= springLen;

            w.wheelVisual.localPosition = Vector3.Lerp(
                w.wheelVisual.localPosition, targetLocalPos, Time.deltaTime * 25f);

            w.wheelVisual.localRotation = Quaternion.Euler(w.spinAngle, steerAngle, 0f);
        }
    }

    // ─────────────────────────────────────────────────────
    //  HELPERS
    // ─────────────────────────────────────────────────────

    float GetEngineTorque(float rpm)
    {
        float x = rpm / peakTorqueRPM;
        float f = Mathf.Exp(-Mathf.Pow((x - 1f) * 1.2f, 2f));
        return maxTorque * Mathf.Max(0.4f, f);
    }

    float ComputeLongTraction(float wheelSpd, float surfaceSpd, float slipPeak)
    {
        if (Mathf.Abs(surfaceSpd) < 0.5f) return 1f;
        float slip = (wheelSpd - surfaceSpd) / Mathf.Abs(surfaceSpd);
        float normalized = slip / slipPeak;
        return Mathf.Clamp(normalized / Mathf.Sqrt(1f + normalized * normalized), -1f, 1f);
    }

    void UpdateRPM()
    {
        if (!engineStarted) { engineRPM = idleRPM; return; }

        float avgWheelSpd = GetAverageDrivenWheelSpeed();

        // FIX (bug): was hardcoded to wheels[0].radius which is wrong for RWD/FWD
        // where index 0 may be an undriven wheel with a different radius.
        float drivenRadius = wheels[0].radius;
        for (int i = 0; i < wheels.Length; i++)
            if (IsWheelDriven(i)) { drivenRadius = wheels[i].radius; break; }

        float wheelRPM = (avgWheelSpd / Mathf.Max(drivenRadius, 0.001f))
                         * gearRatios[currentGear] * finalDrive * 9.55f;

        float effectiveThrottle = Mathf.Abs(actualAccel) * shiftThrottle;
        float targetRPM;

        if (effectiveThrottle > 0.05f)
        {
            float speedRPM = Mathf.Lerp(idleRPM, maxRPM,
                             Mathf.Clamp01(rb.velocity.magnitude / maxSpeed))
                             * gearRatios[currentGear] / gearRatios[1];
            targetRPM = Mathf.Max(wheelRPM, speedRPM * 0.5f, idleRPM);
        }
        else
        {
            targetRPM = Mathf.Max(wheelRPM, idleRPM);
        }

        engineRPM = Mathf.Lerp(engineRPM, targetRPM,
                    Time.fixedDeltaTime * (1f / engineInertia));
        engineRPM = Mathf.Clamp(engineRPM, idleRPM, maxRPM);
    }

    bool IsWheelDriven(int i) =>
        driveType == DriveType.AWD ||
        (driveType == DriveType.FWD && (i == 0 || i == 1)) ||
        (driveType == DriveType.RWD && (i == 2 || i == 3));

    float GetAverageDrivenWheelSpeed()
    {
        float sum = 0f; int count = 0;
        for (int i = 0; i < wheels.Length; i++)
            if (IsWheelDriven(i)) { sum += wheels[i].angularVelocity; count++; }
        return count > 0 ? sum / count : 0f;
    }

    // ─────────────────────────────────────────────────────
    //  PUBLIC ACCESSORS
    // ─────────────────────────────────────────────────────

    public float GetRPM() => engineRPM;
    public bool IsEngineStarted() => engineStarted;
    public bool IsShifting() => isShifting;
    public float GetShiftProgress() => isShifting ? shiftTimer / shiftDelay : 1f;
    public float GetSteerSmoothed() => steerSmoothed;
}