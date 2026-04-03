// Bei der Herstellung dieses Programmiercodes wurde GitHub Copilot eingesetzt.
// Es wurde nur Detaillierte änderungen von mir, Erik Huschenbett, vorgenommen.

using UnityEngine;
using System.Collections.Generic;

public class ObstacleManager : MonoBehaviour
{
    [SerializeField] public GameObject solarFlare; // Referenz zum SolarFlare-Skript
    [SerializeField] private GameObject asteroids; // Parent-Objekt der Asteroiden
    [SerializeField] private GameObject storm; // SmokeEffect-Objekt
    [SerializeField] private GameObject crashedShip; // CrashedShip-Objekt
    [SerializeField] private GameObject ufo; // UFO-Objekt

    private List<GameObject> obstacleObjects = new List<GameObject>(); // Liste der Hindernis-Objekte

    void Start()
    {
        // Hindernisse zur Liste hinzufügen
        if (solarFlare != null) obstacleObjects.Add(solarFlare);
        if (asteroids != null) obstacleObjects.Add(asteroids);
        if (storm != null) obstacleObjects.Add(storm);
        if (crashedShip != null) obstacleObjects.Add(crashedShip);
        if (ufo != null) obstacleObjects.Add(ufo);

        // Deaktiviere alle Hindernisse zu Beginn
        Debug.Log("Spiel gestartet: Deaktiviere alle Hindernisse.");
        DeactivateAllObstacles();
    }

    public void SetActiveObstacleCount(int count)
    {
        // Schritt 1: Deaktiviere alle Hindernisse
        Debug.Log("Anwenden geklickt: Deaktiviere alle Hindernisse.");
        DeactivateAllObstacles();

        // Schritt 2: Begrenze die Anzahl der aktiven Hindernisse
        count = Mathf.Clamp(count, 0, obstacleObjects.Count);
        Debug.Log($"Anzahl der zu aktivierenden Hindernisse: {count}");

        // Schritt 3: Zufällige Auswahl der Hindernisse
        List<GameObject> availableObstacles = new List<GameObject>(obstacleObjects);
        List<GameObject> selectedObstacles = new List<GameObject>();

        for (int i = 0; i < count; i++)
        {
            int randomIndex = Random.Range(0, availableObstacles.Count);
            selectedObstacles.Add(availableObstacles[randomIndex]);
            availableObstacles.RemoveAt(randomIndex);
        }

        // Schritt 4: Aktiviere die ausgewählten Hindernisse
        Debug.Log("Aktiviere die ausgewählten Hindernisse...");
        foreach (var obstacle in selectedObstacles)
        {
            obstacle.SetActive(true); // Hindernis aktivieren
            Debug.Log($"Hindernis aktiviert: {obstacle.name}");
        }

        // Schritt 5: Liste der aktiven Hindernisse ausgeben
        Debug.Log("Aktive Hindernisse:");
        foreach (var obstacle in selectedObstacles)
        {
            Debug.Log($"- {obstacle.name}");
        }
    }

    private void DeactivateAllObstacles()
    {
        foreach (var obj in obstacleObjects)
        {
            if (obj != null)
            {
                obj.SetActive(false);
                Debug.Log($"Hindernis deaktiviert: {obj.name}");

                // Zusätzliche Deaktivierungslogik für spezifische Hindernisse
                var crashedShip = obj.GetComponent<CrashedShip>();
                if (crashedShip != null)
                {
                    crashedShip.DeactivateAllClones();
                }

                var storm = obj.GetComponent<Storm>();
                if (storm != null)
                {
                    storm.DeactivateAllClones();
                }
            }
            else
            {
                Debug.LogWarning("Ein Hindernis in der Liste ist null.");
            }
        }
    }

}
