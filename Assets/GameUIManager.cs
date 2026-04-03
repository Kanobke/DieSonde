// Bei der Herstellung dieses Programmiercodes wurde GitHub Copilot eingesetzt.
// Es wurde nur Detaillierte änderungen von mir, Erik Huschenbett, vorgenommen.

using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro; // Für TextMeshPro
using System.Collections.Generic;

public class GameUIManager : MonoBehaviour
{
    public static GameUIManager Instance { get; private set; }

    [SerializeField] private GameObject signalLostCanvas; // Signal Lost Canvas
    [SerializeField] private GameObject menuCanvas; // Hauptmenü-Canvas
    [SerializeField] private GameObject levelCanvas; // Level-Auswahl-Canvas
    [SerializeField] private GameObject difficultyCanvas; // Schwierigkeitsgrad-Canvas

    [SerializeField] private GameObject staticNoiseBackground;
    [SerializeField] private GameObject victoryBackground;
    [SerializeField] private GameObject signalLost;
    [SerializeField] private GameObject victory;

    [SerializeField] private Slider craterSlider; // Slider für Krater
    private int craterCount; // Zwischenspeicher für Krater
    private float previousCraterValue; // Ursprünglicher Wert des Krater-Sliders
    [SerializeField] private TextMeshProUGUI craterCountText; // TextMeshPro für Krater

    [SerializeField] private Slider obstacleSlider; // Slider für Hindernisse
    private int obstacleCount; // Zwischenspeicher für Hindernisse
    private float previousObstacleValue; // Ursprünglicher Wert des Hindernis-Sliders
    [SerializeField] private TextMeshProUGUI obstacleCountText; // TextMeshPro für Hindernisse
    [SerializeField] private ObstacleManager obstacleManager; // Referenz zum ObstacleManager

    [SerializeField] private GameObject probe; // Referenz zur Sonde
    [SerializeField] private Camera menuCamera; // Referenz zur MenuCamera
    [SerializeField] private Camera mainCamera; // Referenz zur Main Camera

    [SerializeField] private Transform craterRegion1; // Zielort für Krater 1
    [SerializeField] private Transform craterRegion2; // Zielort für Krater 2
    [SerializeField] private Transform craterRegion3; // Zielort für Krater 3
    [SerializeField] private Transform craterRegion4; // Zielort für Krater 4

    [SerializeField] private TextMeshProUGUI warningText; // Text für die SolarFlare-Warnung

    [SerializeField] private Button fullMoonButton; // Gelber Kreis
    [SerializeField] private Button halfMoonButton; // Halb gelb/halb schwarz
    [SerializeField] private GameObject halfMoonOverlay; // Referenz zum HalfMoon-Bild
    [SerializeField] private Button crescentMoonButton; // Schwarz mit etwas gelb
    [SerializeField] private GameObject crescentMoonOverlay; // Referenz zum CrescentMoon-Bild

    private string previousBrightnessState = "FullMoon"; // Speichert den vorherigen Helligkeitszustand



    private void Awake()
    {
        // Singleton-Logik
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    void Start()
    {
        // Zeige das Hauptmenü beim Start
        ShowMenu();

        // Initialisiere die Slider-Anzeigen
        UpdateCraterCountText();
        UpdateObstacleCountText();

        // Slider-Events abonnieren
        craterSlider.onValueChanged.AddListener(delegate { UpdateCraterCountText(); });
        obstacleSlider.onValueChanged.AddListener(delegate { UpdateObstacleCountText(); });

        // Stelle sicher, dass die Warnung zu Beginn ausgeblendet ist
        if (warningText != null)
        {
            warningText.gameObject.SetActive(false);
        }

        // Button-Events zuweisen
        fullMoonButton.onClick.AddListener(SetFullMoonBrightness);
        halfMoonButton.onClick.AddListener(SetHalfMoonBrightness);
        crescentMoonButton.onClick.AddListener(SetCrescentMoonBrightness);
    }


    private void Update()
    {
        // Überwache den Status des signalLostCanvas
        if (signalLostCanvas.activeSelf)
        {
            // Wenn signalLostCanvas aktiv ist, deaktiviere die Overlays
            DeactivateOverlays();
        }
        else
        {
            // Wenn signalLostCanvas deaktiviert ist, stelle die vorherige Helligkeit wieder her
            RestorePreviousBrightness();
        }
    }

    public void SetFullMoonBrightness()
    {
        // Normale Helligkeit
        mainCamera.backgroundColor = Color.white;

        // Deaktiviere alle Overlays
        halfMoonOverlay.SetActive(false);
        crescentMoonOverlay.SetActive(false);

        // Speichere den aktuellen Zustand
        previousBrightnessState = "FullMoon";
    }

    public void SetHalfMoonBrightness()
    {
        // Etwas dunkler
        mainCamera.backgroundColor = Color.white;

        // Aktiviere das HalfMoon-Overlay und deaktiviere das CrescentMoon-Overlay
        halfMoonOverlay.SetActive(true);
        crescentMoonOverlay.SetActive(false);

        // Speichere den aktuellen Zustand
        previousBrightnessState = "HalfMoon";
    }

    public void SetCrescentMoonBrightness()
    {
        // Sehr dunkel
        mainCamera.backgroundColor = Color.white;

        // Aktiviere das CrescentMoon-Overlay und deaktiviere das HalfMoon-Overlay
        halfMoonOverlay.SetActive(false);
        crescentMoonOverlay.SetActive(true);

        // Speichere den aktuellen Zustand
        previousBrightnessState = "CrescentMoon";
    }

    private void DeactivateOverlays()
    {
        // Deaktiviere beide Overlays
        halfMoonOverlay.SetActive(false);
        crescentMoonOverlay.SetActive(false);
    }

    private void RestorePreviousBrightness()
    {
        // Stelle die vorherige Helligkeit basierend auf dem gespeicherten Zustand wieder her
        switch (previousBrightnessState)
        {
            case "FullMoon":
                SetFullMoonBrightness();
                break;
            case "HalfMoon":
                SetHalfMoonBrightness();
                break;
            case "CrescentMoon":
                SetCrescentMoonBrightness();
                break;
            default:
                Debug.LogWarning("Unbekannter Helligkeitszustand: " + previousBrightnessState);
                break;
        }
    }

    public void ShowMenu()
    {
        menuCanvas.SetActive(true);
        levelCanvas.SetActive(false);
        difficultyCanvas.SetActive(false);
        signalLostCanvas.SetActive(false);

        SetProbeActive(false);
        SetMenuCameraActive(true);

        if (probe != null)
        {
            probe.transform.position = new Vector3(0, 10000000, 0); // Standardposition nach dem Gewinnen
            probe.transform.rotation = Quaternion.Euler(0, 124, 0); // Standardrotation

            // Setze die Tilt-Werte zurück
            Controller probeController = probe.GetComponent<Controller>();
            if (probeController != null)
            {
                probeController.ResetTilt();
            }
        }
    }

    private void SetProbeActive(bool isActive)
    {
        // Entferne das Zurücksetzen der Rotation
        if (!isActive)
        {
            // Optional: Setze die Position zurück, aber nicht die Rotation
            probe.transform.position = Vector3.zero;
        }
    }

    public void ShowWarning(string message, float duration)
    {
        if (warningText != null)
        {
            warningText.text = message;
            warningText.gameObject.SetActive(true);
            CancelInvoke(nameof(HideWarning)); // Verhindere Überschneidungen
            Invoke(nameof(HideWarning), duration);
        }
    }

    public void HideWarning()
    {
        if (warningText != null)
        {
            warningText.gameObject.SetActive(false);
        }
    }

    private void SetMenuCameraActive(bool isActive)
    {
        if (menuCamera != null)
        {
            menuCamera.gameObject.SetActive(isActive);
        }

        if (mainCamera != null)
        {
            mainCamera.gameObject.SetActive(!isActive);
        }
    }

    public void ShowLevelSelection()
    {
        // Aktiviere die Level-Auswahl und deaktiviere andere Canvases
        menuCanvas.SetActive(false);
        levelCanvas.SetActive(true);
        signalLostCanvas.SetActive(false);

        if (probe != null)
        {
            probe.transform.position = new Vector3(0, 10000000, 0); // Standardposition nach dem Gewinnen
            probe.transform.rotation = Quaternion.Euler(0, 124, 0); // Standardrotation

            // Setze die Tilt-Werte zurück
            Controller probeController = probe.GetComponent<Controller>();
            if (probeController != null)
            {
                probeController.ResetTilt();
            }
        }
    }

    public void ShowDifficultySettings()
    {
        // Aktiviere die Schwierigkeitsgrad-Einstellungen
        menuCanvas.SetActive(false);
        difficultyCanvas.SetActive(true);

        // Speichere die aktuellen Slider-Werte
        previousCraterValue = craterSlider.value;
        previousObstacleValue = obstacleSlider.value;

        // Deaktiviere die Sonde
        SetProbeActive(false);

        if (probe != null)
        {
            probe.transform.position = new Vector3(0, 10000000, 0); // Standardposition nach dem Gewinnen
            probe.transform.rotation = Quaternion.Euler(0, 124, 0); // Standardrotation

            // Setze die Tilt-Werte zurück
            Controller probeController = probe.GetComponent<Controller>();
            if (probeController != null)
            {
                probeController.ResetTilt();
            }
        }
    }

    public void CloseDifficultySettings()
    {
        // Setze die Slider-Werte auf die vorherigen Werte zurück
        craterSlider.value = previousCraterValue;
        obstacleSlider.value = previousObstacleValue;

        // Zurück ins Hauptmenü
        ShowMenu();
    }

    public void ShowVictoryScreen()
    {
        if(probe != null)
        {
            // Prüfe die Y-Position der Sonde
            if (probe.transform.position.y > 5)
            {
                Debug.LogWarning("VictoryScreen kann nicht angezeigt werden, da die Sonde über Y=5 ist.");
                return;
            }
        }

        // Deaktiviere den SolarFlareManager
        if (obstacleManager != null && obstacleManager.solarFlare != null)
        {
            obstacleManager.solarFlare.SetActive(false);
        }

        if (signalLost != null) signalLost.SetActive(false);
        if (staticNoiseBackground != null) staticNoiseBackground.SetActive(false);

        if (victory != null) victory.SetActive(true);
        if (victoryBackground != null) victoryBackground.SetActive(true);

        Debug.Log("VictoryScreen wird angezeigt. Aktueller Zustand: " + (signalLostCanvas.activeSelf ? "SignalLost aktiv" : "SignalLost inaktiv"));

        if (signalLostCanvas.activeSelf)
        {
            Debug.LogWarning("VictoryScreen kann nicht angezeigt werden, da SignalLostScreen aktiv ist.");
            return;
        }

        if (probe != null)
        {
            probe.transform.position = new Vector3(0, 10000000, 0); // Standardposition nach dem Gewinnen
            probe.transform.rotation = Quaternion.Euler(0, 124, 0); // Standardrotation
            Debug.Log("Sonde wurde nach dem Gewinnen auf die Standardposition (0, 10000, 0) gesetzt.");

            // Setze die Tilt-Werte zurück
            Controller probeController = probe.GetComponent<Controller>();
            if (probeController != null)
            {
                probeController.ResetTilt();
            }
        }

        // Replace the deprecated method with the recommended one
        CraterBorder[] craterBorders = FindObjectsByType<CraterBorder>(FindObjectsSortMode.None);
        foreach (CraterBorder craterBorder in craterBorders)
        {
            craterBorder.TemporarilyDisable();
        }

        signalLostCanvas.SetActive(true);
        menuCanvas.SetActive(false);
        levelCanvas.SetActive(false);
        difficultyCanvas.SetActive(false);

        SetProbeActive(false);
        SetMenuCameraActive(true);
    }

    public void ShowSignalLostScreen()
    {
        // Deaktiviere den SolarFlareManager
        if (obstacleManager != null && obstacleManager.solarFlare != null)
        {
            obstacleManager.solarFlare.SetActive(false);
        }

        if (victory != null) victory.SetActive(false);
        if (victoryBackground != null) victoryBackground.SetActive(false);

        if (signalLost != null) signalLost.SetActive(true);
        if (staticNoiseBackground != null) staticNoiseBackground.SetActive(true);

        Debug.Log("SignalLostScreen wird angezeigt. Aktueller Zustand: " + (victoryBackground.activeSelf ? "Victory aktiv" : "Victory inaktiv"));

        if (probe != null)
        {
            probe.transform.position = new Vector3(0, 10000000, 0); // Standardposition nach dem Gewinnen
            probe.transform.rotation = Quaternion.Euler(0, 124, 0); // Standardrotation
            Debug.Log("Sonde wurde nach dem Verlust auf die Standardposition (0, 10000, 0) gesetzt.");

            // Setze die Tilt-Werte zurück
            Controller probeController = probe.GetComponent<Controller>();
            if (probeController != null)
            {
                probeController.ResetTilt();
            }
        }

        // Replace the deprecated method with the recommended one
        CraterBorder[] craterBorders = FindObjectsByType<CraterBorder>(FindObjectsSortMode.None);
        foreach (CraterBorder craterBorder in craterBorders)
        {
            craterBorder.TemporarilyDisable();
        }

        signalLostCanvas.SetActive(true);
        menuCanvas.SetActive(false);
        levelCanvas.SetActive(false);
        difficultyCanvas.SetActive(false);

        SetProbeActive(false);
        SetMenuCameraActive(true);
    }

    public void StartLevel(int clickedLevel)
    {
        // Bestimme die Zielposition basierend auf dem Krater-Slider
        Transform targetRegion = GetCraterRegion();

        if (probe != null)
        {
            Rigidbody probeRigidbody = probe.GetComponent<Rigidbody>();
            if (probeRigidbody != null)
            {
                // Setze die Geschwindigkeit und Rotation zurück
                probeRigidbody.linearVelocity = Vector3.zero;
                probeRigidbody.angularVelocity = Vector3.zero;
            }

            // Positioniere die Sonde basierend auf der Kraterregion oder Standardposition
            if (targetRegion != null)
            {
                probe.transform.position = targetRegion.position;
            }
            else
            {
                Debug.LogWarning("Keine gültige Kraterregion gefunden. Standardposition wird verwendet.");
                probe.transform.position = Vector3.zero;
            }

            // Setze die Rotation der Sonde zurück
            probe.transform.rotation = Quaternion.Euler(0, 124, 0);

            // Stelle sicher, dass alle Beine wieder an der Sonde sind
            ResetProbeLegs();
        }
        else
        {
            Debug.LogError("Probe-Objekt ist nicht zugewiesen!");
        }

        // Debug-Logs für die Vorgaben des Levels
        Debug.Log($"Level {clickedLevel} wird gestartet.");
        
        // Setze den aktuellen Level im GameManager!
        if (GameManager.Instance != null)
        {
            GameManager.Instance.StartLevel(clickedLevel); 
        }

        // Aktiviere die Sonde
        SetProbeActive(true);

        // Aktiviere die Steuerung
        Controller probeController = probe.GetComponent<Controller>();
        if (probeController != null)
        {
            probeController.PauseController(false);
        }

        // Fülle den Treibstoff wieder auf
        RocketProperties rocketProperties = probe.GetComponent<RocketProperties>();
        if (rocketProperties != null)
        {
            rocketProperties.ResetProperties();
            Debug.Log($"StartLevel: EmptyWeight nach ResetProperties: {rocketProperties.emptyWeight}");
        }

        // Wechsel zur Main Camera
        SetMenuCameraActive(false);

        // Deaktiviere das LevelCanvas
        levelCanvas.SetActive(false);

        // Aktiviere die Asteroiden-Region
        AsteroidSpawner asteroidSpawner = Object.FindFirstObjectByType<AsteroidSpawner>();
        if (asteroidSpawner != null)
        {
            asteroidSpawner.SetActiveCraterRegion(targetRegion);
        }
    }



    private Transform GetCraterRegion()
    {
        int craterValue = Mathf.RoundToInt(craterSlider.value);

        Debug.Log($"Ausgewählter Kraterwert: {craterValue}"); // Debugging

        switch (craterValue)
        {
            case 1:
                return craterRegion1;
            case 2:
                return craterRegion2;
            case 3:
                return craterRegion3;
            case 4:
                return craterRegion4;
            default:
                Debug.LogWarning("Ungültiger Kraterwert: " + craterValue);
                return craterRegion1; // Fallback auf CraterRegion1
        }
    }

    private void ResetProbeLegs()
    {
        LandingHandler landingHandler = probe.GetComponent<LandingHandler>();
        if (landingHandler != null)
        {
            landingHandler.ResetLandingHandler(); // Setzt den Status der Beine zurück
        }
        else
        {
            Debug.LogError("LandingHandler ist nicht zugewiesen!");
        }
    }

    public void QuitGame()
    {
        // Spiel beenden
        Debug.Log("Spiel wird beendet...");
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    public void ApplyDifficultySettings()
    {
        // Lese die Werte der Slider aus und speichere sie
        craterCount = Mathf.RoundToInt(craterSlider.value);
        obstacleCount = Mathf.RoundToInt(obstacleSlider.value);

        Debug.Log($"Schwierigkeit angewendet: Krater = {craterCount}, Hindernisse = {obstacleCount}");

        // Hindernisse basierend auf dem Slider-Wert aktivieren
        if (obstacleManager != null)
        {
            obstacleManager.SetActiveObstacleCount(obstacleCount);
        }

        // Zurück ins Hauptmenü
        ShowMenu();
    }

    public void ApplyObstacleSettings()
    {
        if (obstacleManager != null)
        {
            int obstacleCount = Mathf.RoundToInt(obstacleSlider.value); // Slider-Wert abrufen
            Debug.Log($"Anwenden geklickt: Hindernisse = {obstacleCount}");
            obstacleManager.SetActiveObstacleCount(obstacleCount); // Wert an ObstacleManager übergeben
        }
        else
        {
            Debug.LogError("ObstacleManager ist nicht zugewiesen!");
        }
    }


    private void UpdateCraterCountText()
    {
        if (craterCountText != null)
        {
            craterCountText.text = Mathf.RoundToInt(craterSlider.value).ToString();
        }
    }

    private void UpdateObstacleCountText()
    {
        if (obstacleCountText != null)
        {
            obstacleCountText.text = Mathf.RoundToInt(obstacleSlider.value).ToString();
        }
    }
}
