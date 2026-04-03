// Bei der Herstellung dieses Programmiercodes wurde GitHub Copilot eingesetzt.
// Es wurde nur Detaillierte änderungen von mir, Erik Huschenbett, vorgenommen.

using UnityEngine;

public class CrashedShip : MonoBehaviour
{
    [SerializeField] private Transform[] craterRegions; // Die Kraterregionen
    [SerializeField] private GameObject crashedShipPrefab; // Das Original-Prefab für das CrashedShip
    private GameObject[] crashedShipClones; // Array für die CrashedShip-Klone


    void OnEnable()
    {
        // Aktiviere alle Klone, wenn das Skript aktiviert wird
        ActivateAllClones();
    }

    void OnDisable()
    {
        // Deaktiviere alle Klone, wenn das Skript deaktiviert wird
        DeactivateAllClones();
    }

    void Awake()
    {
        // Initialisiere das Array in Awake, um sicherzustellen, dass es nicht null ist
        crashedShipClones = new GameObject[craterRegions.Length];
    }


    void Start()
    {
        // Erstelle genau einen Clone des CrashedShip in jeder Kraterregion
        for (int i = 0; i < craterRegions.Length; i++)
        {
            if (craterRegions[i] != null && crashedShipPrefab != null)
            {
                GameObject shipClone = Instantiate(crashedShipPrefab, craterRegions[i]);
                shipClone.transform.localPosition = new Vector3(-0.0877f, -0.4982f, -0.2588f);
                shipClone.transform.localRotation = Quaternion.Euler(2.61f, 26.31f, 7.522f);
                shipClone.transform.localScale = new Vector3(0.004f, 0.001666f, 0.004f);

                // Füge zusätzliche Komponenten hinzu
                AddComponentsToClone(shipClone);

                crashedShipClones[i] = shipClone;
            }
            else
            {
                Debug.LogWarning($"CraterRegion oder CrashedShipPrefab ist null für Index {i}");
            }
        }

        // Deaktiviere alle Komponenten im Original-Prefab
        DeactivatePrefabComponents(crashedShipPrefab);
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
        if (clone.GetComponent<CrashedShipCollisionHandler>() == null)
        {
            clone.AddComponent<CrashedShipCollisionHandler>();
        }

        // Aktiviere den Steam-Effekt, falls vorhanden
        ParticleSystem steamEffect = clone.GetComponentInChildren<ParticleSystem>();
        if (steamEffect != null)
        {
            steamEffect.Play();
        }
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

    public void ActivateAllClones()
    {
        foreach (var clone in crashedShipClones)
        {
            if (clone != null)
            {
                clone.SetActive(true);
            }
        }
    }

    public void DeactivateAllClones()
    {
        if (crashedShipClones == null)
        {
            return;
        }

        foreach (var clone in crashedShipClones)
        {
            if (clone != null)
            {
                clone.SetActive(false);
            }
        }
    }

    public class CrashedShipCollisionHandler : MonoBehaviour
    {
        private const float maxImpactForce = 5000f; // Maximale Aufprallkraft

        private void OnCollisionEnter(Collision collision)
        {
            if (collision.gameObject.CompareTag("Sonde"))
            {
                Debug.Log("Die Sonde hat das CrashedShip getroffen!");

                // Fester Kollisionwert für das CrashedShip
                float totalImpactForce = 10000f;

                // Simuliere Explosion
                if (totalImpactForce > maxImpactForce)
                {
                    Debug.Log("Die Sonde explodiert durch die Kollision mit dem CrashedShip!");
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
