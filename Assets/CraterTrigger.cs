// Bei der Herstellung dieses Programmiercodes wurde GitHub Copilot eingesetzt.
// Es wurde nur Detaillierte änderungen von mir, Erik Huschenbett, vorgenommen.

using UnityEngine;

public class CraterTrigger : MonoBehaviour
{
    private bool isInCraterZone = false; // Verfolgt, ob die Rakete im Kraterbereich ist

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Sonde")) // Stelle sicher, dass die Rakete das Tag "Sonde" hat
        {
            Debug.Log("Rakete hat den Kraterbereich betreten!");
            isInCraterZone = true; // Setze den Zustand auf "im Kraterbereich"

            // Versuche, den LandingHandler zu finden und den Multiplikator zu setzen
            LandingHandler landingHandler = other.GetComponent<LandingHandler>();
            if (landingHandler != null)
            {
                landingHandler.impactForceMultiplier = 1000000f; // Setze den Multiplikator auf 1.000.000
                Debug.Log("Multiplikator für Aufprallkraft wurde erhöht.");
            }
            else
            {
                Debug.LogError("LandingHandler konnte nicht gefunden werden!");
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Sonde"))
        {
            Debug.Log("Rakete hat den Kraterbereich verlassen!");
            isInCraterZone = false; // Setze den Zustand auf "außerhalb des Kraterbereichs"

            // Versuche, den LandingHandler zu finden und den Multiplikator zurückzusetzen
            LandingHandler landingHandler = other.GetComponent<LandingHandler>();
            if (landingHandler != null)
            {
                landingHandler.impactForceMultiplier = 1f; // Setze den Multiplikator zurück
                Debug.Log("Multiplikator für Aufprallkraft wurde zurückgesetzt.");
            }
            else
            {
                Debug.LogError("LandingHandler konnte nicht gefunden werden!");
            }
        }
    }

    // Optional: Methode, um den Zustand zu überprüfen
    public bool IsInCraterZone()
    {
        return isInCraterZone;
    }
}

