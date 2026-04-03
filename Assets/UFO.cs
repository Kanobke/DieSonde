// Bei der Herstellung dieses Programmiercodes wurde GitHub Copilot eingesetzt.
// Es wurde nur Detaillierte änderungen von mir, Erik Huschenbett, vorgenommen.

using UnityEngine;

public class UFO : MonoBehaviour
{
    [SerializeField] private GameObject ufoPrefab; // Das UFO-Prefab
    [SerializeField] private Transform[] craterRegions; // Die Kraterregionen
    private GameObject[] ufoClones; // Array für die UFO-Klone

    void OnEnable()
    {
        // Aktiviere alle UFO-Klone, wenn das Skript aktiviert wird
        ActivateAllClones();
    }

    void OnDisable()
    {
        // Deaktiviere alle UFO-Klone, wenn das Skript deaktiviert wird
        DeactivateAllClones();
    }
    void Awake()
    {
        // Initialisiere das Array in Awake, um sicherzustellen, dass es nicht null ist
        ufoClones = new GameObject[craterRegions.Length];
    }

    void Start()
    {
        // Erstelle genau einen Klon des UFOs in jeder Kraterregion
        for (int i = 0; i < craterRegions.Length; i++)
        {
            if (craterRegions[i] != null && ufoPrefab != null)
            {
                GameObject ufoClone = Instantiate(ufoPrefab, craterRegions[i]);
                ufoClone.transform.localPosition = new Vector3(0.262814f, -0.50026f, 0.386842f); // Position
                ufoClone.transform.localRotation = Quaternion.Euler(-0.65f, -1.246f, -4.852f); // Rotation
                ufoClone.transform.localScale = new Vector3(0.02f, 0.005f, 0.02f); // Skalierung

                // Füge zusätzliche Komponenten hinzu
                AddComponentsToClone(ufoClone);

                ufoClones[i] = ufoClone;
            }
        }
        // Deaktiviere alle Komponenten im Original-Prefab
        DeactivatePrefabComponents(ufoPrefab);
    }
    private void DeactivatePrefabComponents(GameObject prefab)
    {
        foreach (var component in prefab.GetComponentsInChildren<MonoBehaviour>(true))
        {
            component.enabled = false;
        }

        foreach (var renderer in prefab.GetComponentsInChildren<Renderer>(true))
        {
            renderer.enabled = false;
        }

        foreach (var collider in prefab.GetComponentsInChildren<Collider>(true))
        {
            collider.enabled = false;
        }

        prefab.SetActive(false); // Deaktiviere das gesamte Prefab
    }

    private void AddComponentsToClone(GameObject clone)
    {
        // Füge Rigidbody hinzu, falls nicht vorhanden
        Rigidbody rb = clone.GetComponent<Rigidbody>();
        if (rb == null)
        {
            rb = clone.AddComponent<Rigidbody>();
        }
        rb.useGravity = false; // Deaktiviere Gravitation
        rb.isKinematic = true; // Stationäres Objekt

        // Füge die Kollisionserkennung hinzu
        if (clone.GetComponent<UFOCollisionHandler>() == null)
        {
            clone.AddComponent<UFOCollisionHandler>();
        }
    }

    private void ActivateAllClones()
    {
        foreach (var clone in ufoClones)
        {
            if (clone != null)
            {
                clone.SetActive(true);
            }
        }
    }

    public void DeactivateAllClones()
    {
        if (ufoClones == null)
        {
            Debug.LogError("ufoClones ist null. Wurde das Array korrekt initialisiert?");
            return;
        }

        foreach (var clone in ufoClones)
        {
            if (clone != null)
            {
                clone.SetActive(false);
            }
        }
    }

    public class UFOCollisionHandler : MonoBehaviour
    {
        private const float maxImpactForce = 5000f; // Maximale Aufprallkraft

        private void OnCollisionEnter(Collision collision)
        {
            if (collision.gameObject.CompareTag("Sonde"))
            {
                Debug.Log("Die Sonde hat das UFO getroffen!");

                // Fester Kollisionwert für das UFO
                float totalImpactForce = 10000f;

                // Simuliere Explosion
                if (totalImpactForce > maxImpactForce)
                {
                    Debug.Log("Die Sonde explodiert durch die Kollision mit dem UFO!");
                    LandingHandler landingHandler = collision.gameObject.GetComponent<LandingHandler>();
                    if (landingHandler != null)
                    {
                        landingHandler.TriggerBigExplosion();
                    }
                }
            }
        }
    }
}
