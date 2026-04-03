// Bei der Herstellung dieses Programmiercodes wurde GitHub Copilot eingesetzt.
// Es wurde nur Detaillierte änderungen von mir, Erik Huschenbett, vorgenommen. 

using UnityEngine;
using UnityEngine.SceneManagement; // Für Szenenwechsel

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; } // Singleton-Instanz

    [SerializeField] private GameObject mainCamera; // Referenz zur MainCamera
    [SerializeField] private GameObject menuCamera; // Referenz zur MenuCamera
    [SerializeField] private GameObject signalLostCanvas; // Referenz zum SignalLostCanvas
    [SerializeField] private GameObject probe; // Referenz zur Sonde

    private bool isGameOver = false; // Status, ob das Spiel vorbei ist
    private int currentLevel = 0; // Fortschritt wird nur zur Laufzeit verwaltet
    private int minusKeyPressCount = 0; // Zählt die Anzahl der "-" Tastendrücke
    private float lastKeyPressTime = 0f; // Zeitstempel des letzten Tastendrucks
    private const float rewindTime = 10f; // Zeit in Sekunden, die zurückgespult wird
    private Vector3[] positionHistory; // Speichert die Positionen der Sonde
    private int historyIndex = 0; // Aktueller Index in der Position-Historie
    private const int historySize = 300; // Anzahl der gespeicherten Positionen (10 Sekunden bei 30 FPS)


    public bool IsLevelSelected { get; private set; } = false; // Status, ob ein Level ausgewählt wurde

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        positionHistory = new Vector3[historySize]; // Initialisiere die Position-Historie

        // Überprüfe, ob alle SerializeField-Felder zugewiesen wurden
        if (mainCamera == null || menuCamera == null || signalLostCanvas == null || probe == null)
        {
            Debug.LogError("Ein oder mehrere SerializeField-Felder sind nicht zugewiesen! Bitte im Unity-Editor überprüfen.");
        }

        Debug.Log($"GameManager initialisiert. Aktueller Level: {currentLevel}");
    }


    public void SetLevelSelected(bool selected)
    {
        IsLevelSelected = selected;
        Debug.Log($"LevelSelected-Status gesetzt: {selected}");
    }

    public int GetCurrentLevel()
    {
        return currentLevel;
    }

    public void StartLevel(int clickedLevel)
    {
        Debug.Log($"StartLevel aufgerufen mit Level: {clickedLevel}");

        // Setze den aktuellen Level auf den angeklickten Level
        currentLevel = clickedLevel;

        // Setze LevelSelected-Status auf true!
        SetLevelSelected(true);

        // Setze Level-Parameter
        LandingHandler landingHandler = Object.FindFirstObjectByType<LandingHandler>();
        if (landingHandler != null)
        {
            landingHandler.SetLevelParameters(clickedLevel);
        }
    }

    public void CompleteLevel(int clickedLevel)
    {
        // Überprüfe, ob der aktuelle Fortschritt kleiner ist als das abgeschlossene Level
        if (currentLevel < clickedLevel)
        {
            currentLevel = clickedLevel;
            Debug.Log($"Level {clickedLevel} abgeschlossen. Fortschritt aktualisiert.");
        }
        else
        {
            Debug.Log($"Level {clickedLevel} abgeschlossen.");
        }
    }

    public void ResetGame()
    {
        isGameOver = false;
        IsLevelSelected = false; // Zurücksetzen des Status

        // Setze die Sonde zurück
        GameObject probe = GameObject.FindWithTag("Sonde");
        if (probe != null)
        {
            // Setze die Raketeneigenschaften zurück
            RocketProperties rocketProperties = probe.GetComponent<RocketProperties>();
            if (rocketProperties != null)
            {
                rocketProperties.ResetProperties();
            }

            // Setze den LandingHandler zurück
            LandingHandler landingHandler = probe.GetComponent<LandingHandler>();
            if (landingHandler != null)
            {
                landingHandler.ResetLandingHandler();
            }
        }

        // Setze Effekte zurück
        if (FX.Instance != null)
        {
            FX.Instance.ResetEffects();
        }

        Debug.Log("Spiel wurde zurückgesetzt. Die Sonde bleibt aktiv und steuerbar.");
    }

    public void TriggerGameOver()
    {
        if (isGameOver) return;
        isGameOver = true;

        // Setze IsLevelSelected auf false
        SetLevelSelected(false);

        Debug.Log("Game Over! Die Sonde wurde zerstört.");
    }

    void Update()
    {
        if (IsInSignalLostScreen())
        {
            if (Input.GetKeyDown(KeyCode.B))
            {
                float currentTime = Time.time;

                if (currentTime - lastKeyPressTime <= 3f)
                {
                    minusKeyPressCount++;
                    Debug.Log($"'B' wurde gedrückt. Aktuelle Anzahl der Klicks: {minusKeyPressCount}");
                }
                else
                {
                    minusKeyPressCount = 1;
                    Debug.Log("'B' wurde gedrückt, aber der Abstand war zu groß. Zähler wird zurückgesetzt.");
                }

                lastKeyPressTime = currentTime;

                if (minusKeyPressCount == 3)
                {
                    RewindTime();
                    minusKeyPressCount = 0;
                }
            }
        }

        // Speichere die Position der Sonde
        if (probe != null)
        {
            positionHistory[historyIndex] = probe.transform.position;
            historyIndex = (historyIndex + 1) % historySize; // Zyklischer Index
        }
    }



    private bool IsInSignalLostScreen()
    {
        GameObject signalLostScreen = GameObject.Find("SignalLostCanvas");
        bool isActive = signalLostScreen != null && signalLostScreen.activeSelf;
        return isActive;
    }


    private void RewindTime()
    {
        Debug.Log($"Zeit wird um {rewindTime} Sekunden zurückgespult!");

        // Zeit zurückspulen, indem relevante Spielobjekte angepasst werden
        if (probe != null)
        {
            RocketProperties rocketProperties = probe.GetComponent<RocketProperties>();
            if (rocketProperties != null)
            {
                rocketProperties.RewindTime(rewindTime);
            }

            // Berechne den Index für die Position von vor 10 Sekunden
            int rewindIndex = (historyIndex - Mathf.RoundToInt(rewindTime * 30) + historySize) % historySize;
            probe.transform.position = positionHistory[rewindIndex];
            Debug.Log($"Sonde wurde zur Position von vor {rewindTime} Sekunden zurückgesetzt: {positionHistory[rewindIndex]}");
        }

        // Effekte zurücksetzen
        if (FX.Instance != null)
        {
            FX.Instance.RewindEffects(rewindTime);
        }

        // SignalLostCanvas deaktivieren
        if (signalLostCanvas != null)
        {
            signalLostCanvas.SetActive(false);
            Debug.Log("SignalLostCanvas wurde deaktiviert.");
        }

        // MenuCamera deaktivieren und MainCamera aktivieren
        if (menuCamera != null)
        {
            menuCamera.SetActive(false);
            Debug.Log("MenuCamera wurde deaktiviert.");
        }

        if (mainCamera != null)
        {
            mainCamera.SetActive(true);
            Debug.Log("MainCamera wurde aktiviert.");
        }

        Debug.Log("Zeit erfolgreich zurückgespult und Kameras sowie UI aktualisiert.");
    }


}
