// Bei der Herstellung dieses Programmiercodes wurde GitHub Copilot eingesetzt.
// Es wurde nur Detaillierte änderungen von mir, Erik Huschenbett, vorgenommen.

using UnityEngine;
using UnityEngine.UI; // Für Button-Komponenten
using System.Collections;

public class SolarFlare : MonoBehaviour
{
    public static SolarFlare Instance { get; private set; } // Singleton-Instanz

    [SerializeField] private GameObject signalLostCanvas; // Das SignalLost-Canvas
    [SerializeField] private Camera menuCamera; // Die MenuCamera
    [SerializeField] private Camera mainCamera; // Die MainCamera
    private bool isActive = false;

    void Awake()
    {
        // Singleton-Logik
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    void Update()
    {
        if (GameManager.Instance != null)
        {
            if (GameManager.Instance.IsLevelSelected)
            {
                if (!isActive)
                {
                    Debug.Log("SolarFlare wird automatisch gestartet.");
                    ActivateSolarFlare();
                }
            }
            else if (isActive)
            {
                Debug.Log("SolarFlare wird deaktiviert, da kein Level aktiv ist.");
                DeactivateSolarFlare();
            }
        }
    }

    public void ActivateSolarFlare()
    {
        if (isActive) return; // Verhindere mehrfaches Starten
        Debug.Log("ActivateSolarFlare wurde aufgerufen.");
        isActive = true;

        // Zeige die Warnung
        if (GameUIManager.Instance != null)
        {
            GameUIManager.Instance.ShowWarning("Warning! Solar Flares!", Mathf.Infinity); // Unendliche Dauer
        }

        StartCoroutine(SolarFlareRoutine());
    }

    private IEnumerator SolarFlareRoutine()
    {
        while (isActive)
        {
            // Steuerung stören mit 1 in 5 Chance jede Sekunde
            Controller controller = Object.FindFirstObjectByType<Controller>();
            if (controller != null && Random.Range(1, 4) == 1) // 1 in 3 Chance
            {
                controller.PauseController(true);
                yield return new WaitForSeconds(0.5f);
                controller.PauseController(false);
            }

            // SignalLostCanvas zufällig anzeigen
            if (Random.Range(1, 16) == 1) // 1 in 15 Chance
            {
                // SignalLostCanvas aktivieren
                signalLostCanvas.SetActive(true);

                // Deaktiviere alle Buttons auf dem SignalLostCanvas
                SetButtonsInteractable(signalLostCanvas, false);

                // MenuCamera aktivieren und MainCamera deaktivieren
                if (menuCamera != null && mainCamera != null)
                {
                    menuCamera.gameObject.SetActive(true);
                    mainCamera.gameObject.SetActive(false);
                }

                // Warte eine Sekunde
                yield return new WaitForSeconds(1f);

                // SignalLostCanvas deaktivieren
                signalLostCanvas.SetActive(false);

                // Aktiviere alle Buttons auf dem SignalLostCanvas
                SetButtonsInteractable(signalLostCanvas, true);

                // MainCamera aktivieren und MenuCamera deaktivieren
                if (menuCamera != null && mainCamera != null)
                {
                    menuCamera.gameObject.SetActive(false);
                    mainCamera.gameObject.SetActive(true);
                }
            }

            // Warte eine Sekunde, bevor die nächste Überprüfung erfolgt
            yield return new WaitForSeconds(1f);
        }
    }

    public void DeactivateSolarFlare()
    {
        if (!isActive) return; // Verhindere mehrfaches Deaktivieren
        isActive = false;
        Debug.Log("SolarFlare wurde deaktiviert.");

        // Verstecke die Warnung
        if (GameUIManager.Instance != null)
        {
            GameUIManager.Instance.HideWarning();
        }

        // Zusätzliche Debug-Ausgabe
        Debug.Log("Warnung wurde versteckt und SolarFlare ist inaktiv.");
    }


    private void SetButtonsInteractable(GameObject canvas, bool interactable)
    {
        Button[] buttons = canvas.GetComponentsInChildren<Button>(true);
        foreach (Button button in buttons)
        {
            button.interactable = interactable;
        }
    }
}
