// Bei der Herstellung dieses Programmiercodes wurde GitHub Copilot eingesetzt.
// Es wurde nur Detaillierte änderungen von mir, Erik Huschenbett, vorgenommen.

using UnityEngine;
using System.Collections.Generic; // Für die Liste der Standbeine
using TMPro; // Für TextMeshPro

public class LandingHandler : MonoBehaviour
{
    private Rigidbody rb;
    public string groundTag = "Terrain_Big"; // Tag des Bodens (anpassbar)
    public RocketProperties rocketProperties; // Referenz zum RocketProperties-Skript

    [SerializeField] private List<BoxCollider> legColliders; // Liste der Standbein-Collider
    [SerializeField] private Camera menuCamera; // Die MenuCamera
    [SerializeField] private Camera mainCamera; // Die MainCamera

    private float maxImpactForce = 5000f; // Maximale Aufprallkraft
    public float impactForceMultiplier = 1f; // Multiplikator für die Aufprallkraft (Standard: 1)
    private float legBreakForce; // Kraft, bei der ein Bein bricht    private const float stopTimeThreshold = 2f; // Zeit, nach der die Geschwindigkeit reduziert wird
    private const float distanceTolerance = 0.1f; // Toleranz für Abstandsänderungen
    private const float slowDownRate = 0.95f; // Faktor, um die Geschwindigkeit allmählich zu reduzieren

    private HashSet<int> brokenLegs = new HashSet<int>(); // Verhindert mehrfaches Brechen desselben Beins
    private bool bigExplosionTriggered = false; // Verhindert mehrfaches Auslösen der großen Explosion

    private float distanceCheckTimer = 0f; // Timer für die Abstandsüberwachung
    private float previousDistance = 0f; // Vorheriger Abstand zur Mondoberfläche
    private bool isLanded = false; // Status, ob die Sonde gelandet ist
    private bool isTouchingGround = false; // Status, ob die Sonde den Boden berührt

    [SerializeField] private TextMeshProUGUI timerText; // TextMeshPro für den Timer
    private float levelTimer = 60f; // Timer für Level 3
    private bool timerActive = false;
    private const float stopTimeThreshold = 2f; // Zeit, nach der die Geschwindigkeit reduziert wird

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        if (rb == null)
        {
            Debug.LogError("Rigidbody fehlt! Bitte Rigidbody-Komponente hinzufügen.");
        }

        // Timer-Text initial ausblenden
        if (timerText != null)
        {
            timerText.gameObject.SetActive(false);
        }
    }

    void FixedUpdate()
    {
        if (!Input.GetKey(KeyCode.Space)) // Nur überprüfen, wenn die Leertaste nicht gedrückt ist
        {
            MonitorLandingStatus();
        }

        // Geschwindigkeit nur reduzieren, wenn gelandet und Boden berührt
        if (isLanded && isTouchingGround)
        {
            ReduceSpeedGradually();
        }

        // Timer für Level 3
        if (GameManager.Instance.IsLevelSelected && GameManager.Instance.GetCurrentLevel() == 3 && timerActive)
        {
            levelTimer -= Time.fixedDeltaTime;

            // Aktualisiere den Timer-Text über die neue Methode
            if (timerText != null)
            {
                UpdateTimerText(timerText, Mathf.CeilToInt(levelTimer));
            }


            // Debug-Log jede Sekunde
            if (Mathf.Floor(levelTimer) != Mathf.Floor(levelTimer + Time.fixedDeltaTime))
            {
                Debug.Log($"Aktueller Timer-Wert: {Mathf.Ceil(levelTimer)} Sekunden");
            }

            // Timer abgelaufen
            if (levelTimer <= 0)
            {
                TriggerBigExplosion();
                Debug.Log("Zeit abgelaufen! Sonde zerstört.");
            }
        }
    }

    public void UpdateTimerText(TextMeshProUGUI timerText, int timeInSeconds)
    {
        if (timerText != null)
        {
            timerText.text = $"Zeit: {timeInSeconds}s";
            Debug.Log($"TimerText aktualisiert: Zeit: {timeInSeconds}s");
        }
    }



    void OnCollisionEnter(Collision collision)
    {
        if (!collision.gameObject.CompareTag(groundTag)) return;

        if (rocketProperties != null && rb != null)
        {
            float baseImpactForce = rocketProperties.GetCurrentWeight() * rb.linearVelocity.magnitude;
            float totalImpactForce = baseImpactForce * impactForceMultiplier;

            Debug.Log($"Aufprallkraft (mit Multiplikator): {totalImpactForce} N");

            foreach (var contact in collision.contacts)
            {
                if (contact.thisCollider == rb.GetComponent<Collider>())
                {
                    isTouchingGround = true;
                }

                for (int i = 0; i < legColliders.Count; i++)
                {
                    if (legColliders[i] == contact.thisCollider && !brokenLegs.Contains(i))
                    {
                        isTouchingGround = true;

                        if (totalImpactForce > maxImpactForce / 2f) // Bein bricht bei halber maxImpactForce
                        {
                            BreakLeg(i);
                        }
                    }
                }
            }

            // Zerstörung bei Überschreiten der maxImpactForce
            if (totalImpactForce > maxImpactForce && !bigExplosionTriggered)
            {
                TriggerBigExplosion();
            }
        }
    }


    public void SetLevelParameters(int levelIndex)
    {
        if (levelIndex == 1)
        {
            maxImpactForce = 5000f; // Standard-Aufprallkraft
            impactForceMultiplier = 1f; // Keine Skalierung
            Debug.Log("Level 1 gestartet: maxImpactForce = 5000 N.");
        }
        else if (levelIndex == 2 || levelIndex == 3)
        {
            maxImpactForce = 2000f; // Reduzierte Aufprallkraft
            impactForceMultiplier = 1f; // Keine Skalierung
            Debug.Log($"Level {levelIndex} gestartet: maxImpactForce = 2000 N.");
        }

        // Aktualisiere legBreakForce basierend auf maxImpactForce
        legBreakForce = maxImpactForce / 2f;

        // Timer-Text für Level 3 sichtbar machen
        if (levelIndex == 3 && timerText != null)
        {
            timerText.gameObject.SetActive(true);
            timerActive = true; // Timer aktivieren
        }
        else if (timerText != null)
        {
            timerText.gameObject.SetActive(false);
            timerActive = false; // Timer deaktivieren
        }
    }



    void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag(groundTag))
        {
            isTouchingGround = false;
        }
    }

    private void MonitorLandingStatus()
    {
        RaycastHit hit;
        if (Physics.Raycast(transform.position, Vector3.down, out hit))
        {
            float currentDistance = hit.distance;

            if (Mathf.Abs(currentDistance - previousDistance) <= distanceTolerance && isTouchingGround)
            {
                distanceCheckTimer += Time.fixedDeltaTime;

                if (distanceCheckTimer >= stopTimeThreshold)
                {
                    if (!isLanded)
                    {
                        isLanded = true;
                        Debug.Log("Sonde ist erfolgreich gelandet!");

                        // Zeige Victory Screen
                        GameUIManager gameUIManager = Object.FindFirstObjectByType<GameUIManager>();
                        if (gameUIManager != null)
                        {
                            gameUIManager.ShowVictoryScreen();
                        }
                    }
                }
            }
            else
            {
                distanceCheckTimer = 0f;
                isLanded = false;
            }

            previousDistance = currentDistance;
        }
        else
        {
            isLanded = false;
            distanceCheckTimer = 0f;
        }
    }



    private void ReduceSpeedGradually()
    {
        bool hasIntactLegTouchingGround = false;

        foreach (var leg in legColliders)
        {
            if (leg != null && !brokenLegs.Contains(legColliders.IndexOf(leg)) && leg.bounds.Intersects(GetGroundBounds()))
            {
                hasIntactLegTouchingGround = true;
                break;
            }
        }

        if (isLanded && (isTouchingGround || hasIntactLegTouchingGround))
        {
            rb.linearVelocity *= slowDownRate;
            rb.angularVelocity *= slowDownRate;
        }
    }

    private Bounds GetGroundBounds()
    {
        GameObject ground = GameObject.FindWithTag(groundTag);
        if (ground != null)
        {
            Collider groundCollider = ground.GetComponent<Collider>();
            if (groundCollider != null)
            {
                return groundCollider.bounds;
            }
        }

        return new Bounds();
    }

    private void BreakLeg(int legIndex)
    {
        if (legIndex < 0 || legIndex >= legColliders.Count) return;

        brokenLegs.Add(legIndex);

        var leg = legColliders[legIndex].gameObject;
        leg.transform.SetParent(null);

        var legRb = leg.AddComponent<Rigidbody>();
        float legMass = rocketProperties.emptyWeight / 10f;
        legRb.mass = legMass;

        rocketProperties.emptyWeight -= legMass;

        FX.Instance.TriggerLegBreakEffect(leg.transform.position, legIndex);

        Debug.Log($"Bein {legIndex + 1} ist abgebrochen! Masse: {legMass:0.00} kg. Neues Leergewicht: {rocketProperties.emptyWeight:0.00} kg");
    }

    public bool IsCrashed()
    {
        return bigExplosionTriggered; // Gibt zurück, ob eine große Explosion ausgelöst wurde
    }


    public void TriggerBigExplosion()
    {
        bigExplosionTriggered = true;

        Debug.Log("TriggerBigExplosion() wurde aufgerufen.");

        FX.Instance.TriggerBigExplosion(transform.position);

        GameUIManager gameUIManager = Object.FindFirstObjectByType<GameUIManager>();
        if (gameUIManager != null)
        {
            gameUIManager.ShowSignalLostScreen();
        }

        if (SolarFlare.Instance != null)
        {
            Debug.Log("SolarFlare wird deaktiviert.");
            SolarFlare.Instance.DeactivateSolarFlare();
        }
        else
        {
            Debug.LogWarning("SolarFlare.Instance ist null.");
        }

        if (menuCamera != null && mainCamera != null)
        {
            menuCamera.gameObject.SetActive(true);
            mainCamera.gameObject.SetActive(false);
            Debug.Log("MenuCamera aktiviert, MainCamera deaktiviert.");
        }
        else
        {
            Debug.LogWarning("MenuCamera oder MainCamera ist nicht zugewiesen.");
        }

        if (GameManager.Instance != null)
        {
            GameManager.Instance.TriggerGameOver();
        }

        // Setze die Sonde auf die Standardposition
        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
        transform.position = new Vector3(0, 10000000, 0);
        transform.rotation = Quaternion.Euler(0, 124, 0); // Standardrotation
        Debug.Log("Sonde wurde nach der Zerstörung auf die Standardposition (0, 10000000, 0) gesetzt.");

        Debug.Log("Große Explosion ausgelöst! Die Sonde wurde zurückgesetzt.");
    }


    public void ResetLandingHandler()
    {
        // Setze den Status zurück
        brokenLegs.Clear();
        bigExplosionTriggered = false;
        isLanded = false;
        isTouchingGround = false;
        distanceCheckTimer = 0f;
        previousDistance = 0f;

        // Setze das Rigidbody-Momentum zurück
        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        // Stelle alle Beine wieder her
        for (int i = 0; i < legColliders.Count; i++)
        {
            var legCollider = legColliders[i];
            if (legCollider != null)
            {
                GameObject leg = legCollider.gameObject;

                // Entferne Rigidbody, falls vorhanden
                Rigidbody legRb = leg.GetComponent<Rigidbody>();
                if (legRb != null)
                {
                    Destroy(legRb);
                }

                // Setze das Bein zurück in die Hierarchie der Sonde
                leg.transform.SetParent(transform);

                // Setze die lokale Position und Rotation des Beins zurück
                leg.transform.localPosition = Vector3.zero;

                // Setze die spezifische Rotation für jedes Bein
                switch (i)
                {
                    case 0:
                        leg.transform.localRotation = Quaternion.Euler(0, -120, 0);
                        break;
                    case 1:
                        leg.transform.localRotation = Quaternion.Euler(0, 120, 0);
                        break;
                    case 2:
                        leg.transform.localRotation = Quaternion.Euler(0, 0, 0);
                        break;
                    default:
                        Debug.LogWarning($"Unbekannter Bein-Index: {i}");
                        break;
                }

                // Stelle sicher, dass der Collider aktiviert ist
                legCollider.enabled = true;
            }
        }

        // Setze das Leergewicht der Sonde zurück
        if (rocketProperties != null)
        {
            rocketProperties.emptyWeight = rocketProperties.fullWeight - rocketProperties.maxFuel;
        }

        Debug.Log("LandingHandler wurde zurückgesetzt und alle Beine wurden wiederhergestellt.");
    }
}
