using UnityEngine;

public class CarPhysics : MonoBehaviour
{
    // Typ pohonu auta: predný, zadný alebo všetky kolesá
    public enum DriveType { FWD, RWD, AWD }
    public DriveType driveType = DriveType.AWD;

    [System.Serializable]
    public class WheelData
    {
        [Header("Vizualizácia")]
        public GameObject wheelPrefab;
        [HideInInspector] public Transform wheelVisual;
        public Vector3 localPosition;
        public bool isFront = false;

        [Header("Riadenie")]
        public float maxSteerAngle = 28f;

        [Header("Odpruženie")]
        public float restLength = 0.35f;
        public float travelUp = 0.15f;
        public float travelDown = 0.20f;
        public float stiffness = 22000f;
        public float damping = 1800f;

        [Header("Koleso")]
        public float radius = 0.33f;
        public float mass = 12f;

        [Header("Trenie")]
        public float slipPeak = 0.12f;
        public float lateralGrip = 1.0f;

        [HideInInspector] public float prevSpringLength = 0f;
        [HideInInspector] public float spinAngle = 0f;
        [HideInInspector] public float angularVelocity = 0f;
        [HideInInspector] public bool isGrounded = false;
        [HideInInspector] public float normalForce = 0f;

        [HideInInspector] public RaycastHit cachedHit;
        [HideInInspector] public bool hitValid = false;
        [HideInInspector] public float cachedSpringLen = 0f;
    }

    [Header("Kolesá")]
    public WheelData[] wheels = new WheelData[4];

    [Header("Karoséria")]
    public float carMass = 420f;
    public float wheelbase = 2.5f;
    public float trackWidth = 1.55f;

    [Header("Motor")]
    public float maxTorque = 120f;
    public float peakTorqueRPM = 5500f;
    public float idleRPM = 850f;
    public float maxRPM = 9000f;
    public float engineInertia = 0.25f;

    [Range(0.05f, 2f)]
    public float enginePowerScale = 0.11f;

    [Header("Prevodovka")]
    public float[] gearRatios = { 0f, 3.8f, 2.5f, 1.6f, 1.1f, 0.80f };
    public float finalDrive = 3.8f;
    public float shiftUpRPM = 5500f;
    public float shiftDownRPM = 1800f;
    public float shiftDelay = 0.20f;
    public int currentGear = 1;

    [Header("Brzdenie")]
    public float brakeTorque = 2800f;
    public float handbrakeTorque = 4000f;

    [Header("Riadenie")]
    public float steerInSpeed = 5f;
    public float steerOutSpeed = 9f;
    public AnimationCurve steerVsSpeed = AnimationCurve.EaseInOut(0f, 1f, 35f, 0.22f);
    public float yawAssistTorque = 32f;
    public float yawDamping = 12f;

    [Header("Bočné trenie")]
    [Range(0f, 1f)]
    public float sideFriction = 0.72f;
    public float rearGripBoost = 1.05f;
    public float lowSpeedGripReduction = 1.00f;
    public float lowSpeedThreshold = 4f;
    public float handbrakeGripMultiplier = 0.35f;

    [Header("Zníženie gripu pri šmyku")]
    public float spinYawThreshold = 1.2f;
    public float spinYawMax = 3.5f;
    public float spinGripMin = 0.60f;

    [Header("Rozdelenie sily pri AWD")]
    [Range(0f, 1f)]
    public float rearTorqueBias = 0.50f;

    [Header("Limity")]
    [Tooltip("Max speed in km/h. 80 = ~22.2 m/s, 85 = ~23.6 m/s")]
    public float maxSpeedKmh = 83f;   // Tu nastavíš maximálnu rýchlosť v km/h
    [HideInInspector] public float maxSpeed = 0f;  // automaticky vypočítané z maxSpeedKmh
    public float extraLinearDrag = 0.05f;

    [Header("Drift drag")]
    public float driftDrag = 6.0f;
    public float driftDragMinSpd = 2.0f;

    [Header("Štart motora")]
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

    void Start()
    {
        // Získame Rigidbody komponent, prípadne ho pridáme
        rb = GetComponent<Rigidbody>();
        if (!rb) rb = gameObject.AddComponent<Rigidbody>();

        // Nastavenie fyziky auta
        rb.mass = carMass;
        rb.drag = 0.10f + extraLinearDrag;
        rb.angularDrag = 4.5f;
        rb.centerOfMass = new Vector3(0f, -0.55f, 0.05f);
        rb.interpolation = RigidbodyInterpolation.Interpolate;

        // Nastavíme oneskorenie štartu motora
        startupTimer = startupDuration;

        // Predvolené gripy pre kolesá, ak nie sú nastavené
        float[] defaultGrip = { 1.0f, 1.0f, 0.95f, 0.95f };
        for (int i = 0; i < wheels.Length; i++)
        {
            if (wheels[i].lateralGrip == 0f)
                wheels[i].lateralGrip = defaultGrip[Mathf.Clamp(i, 0, defaultGrip.Length - 1)];
        }

        // Vytvoríme vizuály kolies a nastavíme počiatočné hodnoty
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
            else
            {
                Debug.LogWarning($"CarPhysics: koleso [{i}] nema priradeny prefab.");
            }
        }
    }

    void Update()
    {
        // Načítame input od hráča
        inputSteer = Input.GetAxis("Horizontal");
        inputAccel = Input.GetAxis("Vertical");
        inputHandbrake = Input.GetButton("Jump");
        inputBrake = Input.GetKey(KeyCode.Space) && !inputHandbrake;

        // Vyhladenie volantu, aby sa neotáčal príliš náhle
        float steerSpeed = Mathf.Abs(inputSteer) > Mathf.Abs(steerSmoothed) ? steerInSpeed : steerOutSpeed;
        steerSmoothed = Mathf.MoveTowards(steerSmoothed, inputSteer, steerSpeed * Time.deltaTime);

        // Riadenie štartu motora a vizuálov kolies
        HandleStartup();
        UpdateWheelVisuals();
    }

    void FixedUpdate()
    {
        // Prevod km/h na m/s pre fyziku
        maxSpeed = maxSpeedKmh / 3.6f;

        CacheWheelRaycasts();
        HandleGears();

        // Spracujeme všetky kolesá
        for (int i = 0; i < wheels.Length; i++)
            ProcessWheel(i);

        ApplyArcadeSteering();
        ApplyLateralFriction();
        ApplyDriftDrag();

        // Obmedzíme maximálnu rýchlosť auta
        rb.velocity = Vector3.ClampMagnitude(rb.velocity, maxSpeed);

        // Aktualizácia RPM motora podľa rýchlosti kolies
        UpdateRPM();
    }

    void CacheWheelRaycasts()
    {
        // Ignorujeme kolízie s vrstvou Car
        int mask = ~LayerMask.GetMask("Car");

        for (int i = 0; i < wheels.Length; i++)
        {
            var w = wheels[i];
            Vector3 worldPos = transform.TransformPoint(w.localPosition);
            float rayLen = w.restLength + w.travelDown + w.radius;

            // Raycast smerom nadol na zistenie kontaktu s terénom
            w.hitValid = Physics.Raycast(worldPos, -transform.up, out w.cachedHit, rayLen, mask);

            if (w.hitValid)
            {
                // Vypočítame dĺžku pružiny podľa vzdialenosti od povrchu
                w.cachedSpringLen = Mathf.Clamp(
                    w.cachedHit.distance - w.radius,
                    w.restLength - w.travelUp,
                    w.restLength + w.travelDown
                );
            }
            else
            {
                // Keď koleso nič netrafí, použijeme maximálny zdvih
                w.cachedSpringLen = w.restLength + w.travelDown;
            }
        }
    }

    void HandleStartup()
    {
        // Odpočítavame čas štartu motora
        if (engineStarted) return;
        startupTimer -= Time.deltaTime;
        if (startupTimer <= 0f) engineStarted = true;
    }

    void HandleGears()
    {
        // Cooldown medzi preradeniami
        if (shiftCooldown > 0f) shiftCooldown -= Time.fixedDeltaTime;

        // Určíme smer plynu
        int desiredDir = inputAccel > 0.1f ? 1 : inputAccel < -0.1f ? -1 : 0;

        // Bez oneskorenia pri zmene smeru
        actualAccel = desiredDir != 0 ? inputAccel : 0f;

        if (desiredDir != 0)
            prevGearDir = desiredDir;

        // Ak práve prebieha radenie, riešime časovanie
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
            }
        }
        else
        {
            shiftThrottle = 1f;
        }

        if (!engineStarted) return;

        currentGear = Mathf.Clamp(currentGear, 1, gearRatios.Length - 1);

        // Automatické radenie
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

    void ProcessWheel(int i)
    {
        var w = wheels[i];
        bool isRear = (i == 2 || i == 3);

        // Reset stavu kolesa na začiatku spracovania
        w.isGrounded = false;
        w.normalForce = 0f;

        // Ak raycast nič netrafil, koleso nie je na zemi
        if (!w.hitValid) return;

        w.isGrounded = true;

        // Výpočet pruženia
        float springLength = w.cachedSpringLen;
        float springVel = (springLength - w.prevSpringLength) / Time.fixedDeltaTime;
        w.prevSpringLength = springLength;

        float suspForce = (w.stiffness * (w.restLength - springLength)) - (w.damping * springVel);
        w.normalForce = Mathf.Max(0f, suspForce);

        // Aplikácia sily odpruženia na auto
        rb.AddForceAtPosition(transform.up * suspForce, w.cachedHit.point, ForceMode.Force);

        Vector3 wheelVel = rb.GetPointVelocity(w.cachedHit.point);
        float forwardSpeed = Vector3.Dot(wheelVel, transform.forward);

        float staticWheelLoad = (carMass * 9.81f) / wheels.Length;
        float forceLimit = Mathf.Max(staticWheelLoad * 1.35f, w.normalForce * 1.35f);

        // Ak je koleso poháňané a hráč dáva plyn
        if (engineStarted && IsWheelDriven(i) && Mathf.Abs(actualAccel) > 0.01f)
        {
            // Skrti plyn, keď sa blížime k maxSpeed
            float speedRatio = rb.velocity.magnitude / Mathf.Max(maxSpeed, 0.1f);
            float throttleCut = Mathf.Clamp01(1f - Mathf.Pow(speedRatio, 3f));

            float eTorque = GetEngineTorque(engineRPM)
                * actualAccel
                * gearRatios[currentGear]
                * finalDrive
                * shiftThrottle
                * throttleCut;

            // AWD rozdelenie sily medzi predok a zadok
            if (driveType == DriveType.AWD)
                eTorque *= isRear ? rearTorqueBias * 2f : (1f - rearTorqueBias) * 2f;

            float driveForce = (eTorque / Mathf.Max(w.radius, 0.001f)) * enginePowerScale;
            driveForce = Mathf.Clamp(driveForce, -forceLimit, forceLimit);

            rb.AddForceAtPosition(transform.forward * driveForce, w.cachedHit.point, ForceMode.Force);

            float targetAngularVel = forwardSpeed / Mathf.Max(w.radius, 0.001f);
            w.angularVelocity = Mathf.Lerp(w.angularVelocity, targetAngularVel, Time.fixedDeltaTime * 12f);

            float torqueFeedback = eTorque * 0.02f;
            w.angularVelocity += (torqueFeedback / Mathf.Max(w.mass, 0.1f)) * Time.fixedDeltaTime;
        }
        else
        {
            // Keď auto neťahá motor, kolesá sa vracajú podľa rýchlosti
            float targetAngularVel = forwardSpeed / Mathf.Max(w.radius, 0.001f);
            w.angularVelocity = Mathf.Lerp(w.angularVelocity, targetAngularVel, Time.fixedDeltaTime * 10f);

            // Motorové brzdenie
            float engineBrake = Mathf.Lerp(40f, 100f, Mathf.InverseLerp(1, gearRatios.Length - 1, currentGear));
            w.angularVelocity = Mathf.MoveTowards(w.angularVelocity, 0f, engineBrake * Time.fixedDeltaTime);
        }

        // Bežné brzdenie
        if (inputBrake)
        {
            float brakeForce = Mathf.Min(brakeTorque, Mathf.Abs(forwardSpeed) * 150f + brakeTorque * 0.5f);
            rb.AddForceAtPosition(
                -transform.forward * Mathf.Sign(forwardSpeed) * brakeForce,
                w.cachedHit.point,
                ForceMode.Force
            );

            w.angularVelocity = Mathf.MoveTowards(
                w.angularVelocity, 0f,
                (brakeTorque / Mathf.Max(w.mass, 0.1f)) * Time.fixedDeltaTime
            );
        }

        // Ručná brzda na zadných kolesách
        if (inputHandbrake && isRear)
        {
            rb.AddForceAtPosition(
                -transform.forward * Mathf.Sign(forwardSpeed) * handbrakeTorque,
                w.cachedHit.point,
                ForceMode.Force
            );

            w.angularVelocity = Mathf.MoveTowards(
                w.angularVelocity, 0f,
                (handbrakeTorque / Mathf.Max(w.mass, 0.1f)) * Time.fixedDeltaTime
            );
        }

        // Limit rýchlosti otáčania kolesa
        w.angularVelocity = Mathf.Clamp(w.angularVelocity, -300f, 300f);
    }

    void ApplyArcadeSteering()
    {
        // Pomoc pri zatáčaní podľa rýchlosti
        float speed = rb.velocity.magnitude;
        float factor = steerVsSpeed.Evaluate(speed);
        float dir = Mathf.Sign(Vector3.Dot(rb.velocity, transform.forward));
        if (Mathf.Abs(dir) < 0.01f) dir = 1f;

        rb.AddTorque(
            Vector3.up * (steerSmoothed * factor * yawAssistTorque * 0.45f * dir),
            ForceMode.Acceleration
        );

        // Tlmenie rotácie okolo osi Y
        float yawRate = Vector3.Dot(rb.angularVelocity, Vector3.up);
        rb.AddTorque(Vector3.up * (-yawRate * yawDamping * 1.35f), ForceMode.Acceleration);
    }

    void ApplyLateralFriction()
    {
        int groundedCount = 0;
        foreach (var wheel in wheels)
            if (wheel.isGrounded) groundedCount++;

        if (groundedCount == 0) return;

        // Potlačenie bočného šmyku každého kolesa
        for (int i = 0; i < wheels.Length; i++)
        {
            var w = wheels[i];
            bool isFront = (i == 0 || i == 1);
            bool isRear = (i == 2 || i == 3);

            if (!w.isGrounded || !w.hitValid) continue;

            Vector3 hitPoint = w.cachedHit.point;
            Vector3 wheelVel = rb.GetPointVelocity(hitPoint);

            float steerAngle = isFront ? w.maxSteerAngle * steerSmoothed : 0f;
            Quaternion steerRot = Quaternion.AngleAxis(steerAngle, transform.up);

            Vector3 wheelRight = steerRot * transform.right;
            float sideVel = Vector3.Dot(wheelVel, wheelRight);

            float speed = rb.velocity.magnitude;
            float grip = sideFriction * w.lateralGrip;

            if (isRear) grip *= rearGripBoost;

            if (speed < lowSpeedThreshold)
                grip *= Mathf.Lerp(lowSpeedGripReduction, 1f, speed / lowSpeedThreshold);

            if (inputHandbrake && isRear)
                grip *= handbrakeGripMultiplier;

            float yawRate = Mathf.Abs(Vector3.Dot(rb.angularVelocity, Vector3.up));
            float spinFactor = Mathf.InverseLerp(spinYawThreshold, spinYawMax, yawRate);
            float spinGripMult = Mathf.Lerp(1f, spinGripMin, spinFactor);
            if (isRear) grip *= spinGripMult;

            if (isFront)
                grip *= Mathf.Lerp(1.25f, 1.05f, Mathf.InverseLerp(0f, 30f, speed));

            float deltaSideVel = -sideVel;
            float accelNeeded = deltaSideVel / Time.fixedDeltaTime;

            float maxAccel = Mathf.Max(20f, grip * 72f);
            accelNeeded = Mathf.Clamp(accelNeeded, -maxAccel, maxAccel);

            rb.AddForceAtPosition(wheelRight * accelNeeded, hitPoint, ForceMode.Acceleration);
        }
    }

    void ApplyDriftDrag()
    {
        // Dodatočný odpor pri driftovaní
        Vector3 v = rb.velocity;
        float spd = v.magnitude;
        if (spd < driftDragMinSpd) return;

        float side = Mathf.Abs(Vector3.Dot(v, transform.right));
        float fwd = Mathf.Abs(Vector3.Dot(v, transform.forward));
        float slip01 = Mathf.Clamp01(side / (fwd + 0.1f));

        rb.AddForce(-v.normalized * driftDrag * slip01, ForceMode.Acceleration);
    }

    void UpdateWheelVisuals()
    {
        // Aktualizácia vizuálnej polohy a rotácie kolies
        for (int i = 0; i < wheels.Length; i++)
        {
            var w = wheels[i];
            if (w.wheelVisual == null) continue;

            bool isFront = (i == 0 || i == 1);

            w.spinAngle += w.angularVelocity * Mathf.Rad2Deg * Time.deltaTime;
            w.spinAngle %= 360f;

            float steerAngle = isFront ? w.maxSteerAngle * steerSmoothed : 0f;
            float springLen = w.hitValid ? w.cachedSpringLen : w.restLength + w.travelDown;

            Vector3 targetLocalPos = w.localPosition;
            targetLocalPos.y -= springLen;

            w.wheelVisual.localPosition = Vector3.Lerp(
                w.wheelVisual.localPosition,
                targetLocalPos,
                Time.deltaTime * 25f
            );

            w.wheelVisual.localRotation = Quaternion.Euler(w.spinAngle, steerAngle, 0f);
        }
    }

    float GetEngineTorque(float rpm)
    {
        // Krivka výkonu motora podľa RPM
        float x = rpm / peakTorqueRPM;
        float f = Mathf.Exp(-Mathf.Pow((x - 1f) * 1.2f, 2f));
        return maxTorque * Mathf.Max(0.4f, f);
    }

    void UpdateRPM()
    {
        // Keď motor ešte nebeží, držíme idle RPM
        if (!engineStarted)
        {
            engineRPM = idleRPM;
            return;
        }

        float avgWheelSpd = GetAverageDrivenWheelSpeed();

        float drivenRadius = wheels[0].radius;
        for (int i = 0; i < wheels.Length; i++)
        {
            if (IsWheelDriven(i))
            {
                drivenRadius = wheels[i].radius;
                break;
            }
        }

        float wheelRPM = (avgWheelSpd / Mathf.Max(drivenRadius, 0.001f)) * (60f / (2f * Mathf.PI));
        float rawRPM = wheelRPM * gearRatios[currentGear] * finalDrive;

        float targetRPM = Mathf.Clamp(rawRPM, idleRPM, maxRPM);

        if (Mathf.Abs(actualAccel) > 0.01f)
            targetRPM = Mathf.Max(targetRPM, idleRPM + (maxRPM - idleRPM) * Mathf.Abs(actualAccel) * 0.15f);

        engineRPM = Mathf.Lerp(engineRPM, targetRPM, Time.fixedDeltaTime / engineInertia);
        engineRPM = Mathf.Clamp(engineRPM, idleRPM, maxRPM);
    }

    float GetAverageDrivenWheelSpeed()
    {
        // Priemerná rýchlosť všetkých poháňaných kolies
        float total = 0f;
        int count = 0;
        for (int i = 0; i < wheels.Length; i++)
        {
            if (IsWheelDriven(i))
            {
                total += Mathf.Abs(wheels[i].angularVelocity) * wheels[i].radius;
                count++;
            }
        }
        return count > 0 ? total / count : 0f;
    }

    bool IsWheelDriven(int i)
    {
        // Určí, ktoré kolesá sú poháňané podľa typu pohonu
        switch (driveType)
        {
            case DriveType.FWD: return i == 0 || i == 1;
            case DriveType.RWD: return i == 2 || i == 3;
            case DriveType.AWD: return true;
            default: return false;
        }
    }

    // Vracia rýchlosť auta v km/h
    public float GetSpeedKmh()
    {
        return rb != null ? rb.velocity.magnitude * 3.6f : 0f;
    }

    // Verejné metódy pre CarEngineAudio
    public bool IsEngineStarted() => engineStarted;
    public bool IsShifting() => isShifting;
    public float GetRPM() => engineRPM;
}