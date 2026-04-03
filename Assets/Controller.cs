// Bei der Herstellung dieses Programmiercodes wurde GitHub Copilot eingesetzt.
// Es wurde nur Detaillierte änderungen von mir, Erik Huschenbett, vorgenommen.

using UnityEngine;

public class Controller : MonoBehaviour
{
    public float moveSpeed = 5f; // Bewegungsgeschwindigkeit
    public float rotationSpeed = 100f; // Normale Rotationsgeschwindigkeit
    public float maxAscendSpeed = 10f; // Maximale Aufstiegsgeschwindigkeit
    public float ascendAcceleration = 1f; // Beschleunigung nach oben
    public float moonGravity = -1.62f; // Mondgravitation (in m/s², negativ für Abwärtskraft)
    public float tiltSpeed = 5f; // Geschwindigkeit der Neigungsänderung
    public float brakeAccelerationMultiplier = 2f; // Multiplikator für die Bremskraft
    public RocketProperties rocketProperties; // Referenz zum RocketProperties-Skript

    private Rigidbody rb;
    private float currentTiltX = 0f; // Aktuelle Neigung (vorne/hinten)
    private float currentTiltZ = 0f; // Aktuelle Neigung (links/rechts)
    private float currentAscendSpeed = 0f; // Aktuelle Aufstiegsgeschwindigkeit
    private bool isPaused = false; // Status, ob die Steuerung pausiert ist

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        if (rb == null)
        {
            Debug.LogError("Rigidbody fehlt! Bitte Rigidbody-Komponente hinzufügen.");
        }
    }

    void FixedUpdate()
    {
        if (isPaused) return; // Pausiere die Steuerung, wenn das Menü aktiv ist

        HandleTilt(); // Aktualisiere die Tilt-Werte
        HandleMovement(); // Verarbeite die Bewegung
        ApplyMoonGravity(); // Wende die Mondgravitation an

        // Fixiere die Y-Rotation der Sonde auf 125 Grad
        Vector3 fixedRotation = transform.eulerAngles;
        fixedRotation.y = 125f;
        transform.eulerAngles = fixedRotation;
    }

    void HandleTilt()
    {
        // Aktualisiere die Tilt-Werte basierend auf den Eingaben
        if (Input.GetKey(KeyCode.W))
        {
            currentTiltX += tiltSpeed * Time.fixedDeltaTime;
        }
        else if (Input.GetKey(KeyCode.S))
        {
            currentTiltX -= tiltSpeed * Time.fixedDeltaTime;
        }

        if (Input.GetKey(KeyCode.A))
        {
            currentTiltZ += tiltSpeed * Time.fixedDeltaTime;
        }
        else if (Input.GetKey(KeyCode.D))
        {
            currentTiltZ -= tiltSpeed * Time.fixedDeltaTime;
        }

        // Setze die Rotation basierend auf der Neigung
        transform.rotation = Quaternion.Euler(currentTiltX, transform.eulerAngles.y, currentTiltZ);
    }

    void HandleMovement()
    {
        if (Input.GetKey(KeyCode.Space) && rocketProperties != null && rocketProperties.HasFuel())
        {
            FX.Instance?.PlayThrustEffect();

            float ascendPower = ascendAcceleration;

            if (Input.GetKey(KeyCode.LeftShift))
            {
                ascendPower *= brakeAccelerationMultiplier;
            }

            currentAscendSpeed += ascendPower * Time.fixedDeltaTime;
            currentAscendSpeed = Mathf.Clamp(currentAscendSpeed, 0, maxAscendSpeed);

            if (!rocketProperties.ConsumeFuel(ascendPower))
            {
                Debug.Log("Treibstoff leer, Antrieb deaktiviert!");
            }
        }
        else
        {
            FX.Instance?.StopThrustEffect();
            currentAscendSpeed = Mathf.Lerp(currentAscendSpeed, 0, Time.fixedDeltaTime);
        }

        if (rb != null)
        {
            Vector3 thrustDirection = Quaternion.Euler(currentTiltX, transform.eulerAngles.y, currentTiltZ) * Vector3.up;
            rb.AddForce(thrustDirection * currentAscendSpeed, ForceMode.Force);
        }
    }

    void ApplyMoonGravity()
    {
        if (rb != null)
        {
            Vector3 gravityForce = Vector3.up * moonGravity;
            rb.AddForce(gravityForce, ForceMode.Acceleration);
        }
    }

    public void PauseController(bool pause)
    {
        isPaused = pause; // Steuerung pausieren oder fortsetzen
    }

    public void ResetTilt()
    {
        currentTiltX = 0f;
        currentTiltZ = 0f;
    }
}
