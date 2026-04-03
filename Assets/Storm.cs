// Bei der Herstellung dieses Programmiercodes wurde GitHub Copilot eingesetzt.
// Es wurde nur Detaillierte änderungen von mir, Erik Huschenbett, vorgenommen.

using UnityEngine;

public class Storm : MonoBehaviour
{
    [SerializeField] private ParticleSystem smokeEffect; // Der Effekt für den Sturm
    [SerializeField] private Transform[] craterRegions; // Die Kraterregionen
    private GameObject[] stormClones; // Array für die Sturm-Klone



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
        stormClones = new GameObject[craterRegions.Length];
    }


    void Start()
    {
        for (int i = 0; i < craterRegions.Length; i++)
        {
            if (craterRegions[i] != null && smokeEffect != null)
            {
                GameObject stormClone = Instantiate(smokeEffect.gameObject, craterRegions[i]);
                stormClone.transform.localPosition = Vector3.zero;
                stormClone.transform.localRotation = Quaternion.identity;
                stormClones[i] = stormClone;

                // Starte den Partikeleffekt direkt
                var particleSystem = stormClone.GetComponent<ParticleSystem>();
                if (particleSystem != null)
                {
                    particleSystem.Play();
                }
            }
            else
            {
                Debug.LogWarning($"CraterRegion oder SmokeEffect ist null für Index {i}");
            }
        }

        // Deaktiviere alle Komponenten im Original-Prefab
        if (smokeEffect != null)
        {
            DeactivatePrefabComponents(smokeEffect.gameObject);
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
        foreach (var clone in stormClones)
        {
            if (clone != null)
            {
                clone.SetActive(true);
            }
        }
    }

    public void DeactivateAllClones()
{
    if (stormClones == null)
    {
        Debug.LogError("stormClones ist null. Wurde das Array korrekt initialisiert?");
        return;
    }

    foreach (var clone in stormClones)
    {
        if (clone != null)
        {
            clone.SetActive(false);
        }
    }
}
}
