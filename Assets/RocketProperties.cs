// Bei der Herstellung dieses Programmiercodes wurde GitHub Copilot eingesetzt.
// Es wurde nur Detaillierte änderungen von mir, Erik Huschenbett, vorgenommen.

using UnityEngine;
using UnityEngine.UI; // Für die UI-Komponenten
using TMPro; // Für TextMeshPro-Komponenten

public class RocketProperties : MonoBehaviour
{
    public float maxFuel = 100f; // Maximale Treibstoffmenge
    public float fuelConsumptionRate = 1f; // Treibstoffverbrauch pro Sekunde bei aktivem Antrieb
    public Slider fuelSlider; // Referenz zur UI-Leiste

    public float emptyWeight = 643.33f; // Gewicht der Sonde ohne Treibstoff (1/3 von 1930 kg)
    public float fullWeight = 1930f; // Gewicht der Sonde mit vollem Treibstoff
    public TextMeshProUGUI weightText; // UI-Text für das aktuelle Gewicht
    public TextMeshProUGUI speedText; // UI-Text für die Geschwindigkeit
    public TextMeshProUGUI distanceText; // UI-Text für den Abstand zur Mondoberfläche

    private float currentFuel; // Aktueller Treibstoffstand
    private Rigidbody rb; // Referenz zum Rigidbody der Sonde

    void Start()
    {
        // Initialisiere den Treibstoff
        currentFuel = maxFuel;

        // Initialisiere die Treibstoffanzeige
        if (fuelSlider != null)
        {
            fuelSlider.maxValue = maxFuel;
            fuelSlider.value = currentFuel;
        }

        // Referenz zum Rigidbody
        rb = GetComponent<Rigidbody>();
        if (rb == null)
        {
            Debug.LogError("Rigidbody fehlt! Bitte Rigidbody-Komponente hinzufügen.");
        }
    }

    void Update()
    {
        // Aktualisiere die Treibstoffanzeige
        UpdateFuelUI();

        // Aktualisiere die Gewichtsanzeige
        UpdateWeightUI();

        // Aktualisiere die Geschwindigkeit und den Abstand zur Mondoberfläche
        UpdateSpeedAndDistanceUI();
    }
    public void RewindTime(float seconds)
    {
        // Berechne den Treibstoffverbrauch, der in der zurückgespulten Zeit stattgefunden hätte
        float fuelRewind = fuelConsumptionRate * seconds;

        // Erhöhe den Treibstoffstand, aber überschreite nicht das Maximum
        currentFuel = Mathf.Clamp(currentFuel + fuelRewind, 0, maxFuel);

        // Aktualisiere die UI
        UpdateFuelUI();
        UpdateWeightUI();

        Debug.Log($"Raketeneigenschaften wurden um {seconds} Sekunden zurückgespult. Aktueller Treibstoff: {currentFuel}");
    }

    public bool ConsumeFuel(float amount)
    {
        if (currentFuel > 0)
        {
            currentFuel -= amount * Time.deltaTime;
            currentFuel = Mathf.Clamp(currentFuel, 0, maxFuel);
            return true; // Treibstoffverbrauch erfolgreich
        }
        return false; // Kein Treibstoff mehr
    }

    public float GetCurrentWeight()
    {
        // Berechne das aktuelle Gewicht basierend auf dem Treibstoffstand
        float fuelWeight = (currentFuel / maxFuel) * (fullWeight - emptyWeight);
        return emptyWeight + fuelWeight;
    }

    public bool HasFuel()
    {
        return currentFuel > 0;
    }

    private void UpdateFuelUI()
    {
        if (fuelSlider != null)
        {
            fuelSlider.value = currentFuel;
        }
    }

    private void UpdateWeightUI()
    {
        if (weightText != null)
        {
            weightText.text = $"Gewicht: {GetCurrentWeight():0.00} kg";
        }
    }

    private void UpdateSpeedAndDistanceUI()
    {
        if (rb != null)
        {
            // Geschwindigkeit berechnen
            float speed = rb.linearVelocity.magnitude;
            if (speedText != null)
            {
                speedText.text = $"Geschwindigkeit: {speed:0.00} m/s";
            }

            // Abstand zur Mondoberfläche berechnen
            RaycastHit hit;
            if (Physics.Raycast(transform.position, Vector3.down, out hit))
            {
                float distance = hit.distance;
                if (distanceText != null)
                {
                    distanceText.text = $"Abstand: {distance:0.00} m";
                }
            }
        }
    }

    public void ResetProperties()
    {
        // Setze den Treibstoff auf den Maximalwert zurück
        currentFuel = maxFuel;

        // Stelle sicher, dass das Leergewicht korrekt bleibt
        emptyWeight = 643.33f;

        // Aktualisiere die UI
        UpdateFuelUI();
        UpdateWeightUI();

        Debug.Log($"Raketeneigenschaften wurden zurückgesetzt. EmptyWeight: {emptyWeight}, CurrentFuel: {currentFuel}");
    }


}

