// Bei der Herstellung dieses Programmiercodes wurde GitHub Copilot eingesetzt.
// Es wurde nur Detaillierte änderungen von mir, Erik Huschenbett, vorgenommen.

using UnityEngine;

public class FX : MonoBehaviour
{
    public static FX Instance { get; private set; }

    [SerializeField] private ParticleSystem thrustEffect; // Partikelsystem für den Antrieb
    [SerializeField] private ParticleSystem bigExplosionEffect; // Effekt für große Explosionen
    [SerializeField] private ParticleSystem[] smallExplosionEffects; // Kleine Explosionen für jedes Bein
    [SerializeField] private ParticleSystem[] fireEffects; // Feuer-Effekte für jedes Bein

    private Transform target; // Die Kamera, der die Effekte folgen sollen
    public Vector3 offset = new Vector3(-75, -15, -135); // Offset relativ zur Kamera

    private bool[] fireActive; // Verfolgt, ob der Feuer-Effekt für jedes Bein aktiv ist
    private bool bigExplosionTriggered = false; // Verhindert mehrfaches Auslösen der großen Explosion

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject); // Behalte die Instanz beim Szenenwechsel

        // Initialisiere den Status der Feuer-Effekte
        if (fireEffects != null)
        {
            fireActive = new bool[fireEffects.Length];
        }
    }

    void Start()
    {
        // Initialisiere Referenzen, falls sie fehlen
        if (thrustEffect == null || bigExplosionEffect == null || smallExplosionEffects == null || fireEffects == null)
        {
            InitializeReferences();
        }
    }

    void LateUpdate()
    {
        if (target != null)
        {
            // Positioniere die Partikelzone relativ zur Kamera mit dem Offset
            transform.position = target.position + offset;
        }
    }

    public void AttachToCamera(Transform cameraTransform)
    {
        // Binde die Effekte an die Kamera
        target = cameraTransform;
    }

    public void PlayThrustEffect()
    {
        if (thrustEffect != null && !thrustEffect.isPlaying)
        {
            thrustEffect.Play();
        }
    }

    public void StopThrustEffect()
    {
        if (thrustEffect != null && thrustEffect.isPlaying)
        {
            thrustEffect.Stop();
        }
    }

    public void TriggerBigExplosion(Vector3 position)
    {
        if (bigExplosionEffect != null && !bigExplosionTriggered)
        {
            bigExplosionTriggered = true; // Große Explosion nur einmal auslösen
            var explosion = Instantiate(bigExplosionEffect, position, Quaternion.identity);
            explosion.Play();
            Destroy(explosion.gameObject, explosion.main.duration); // Zerstöre das Partikelsystem nach Ablauf
        }
    }
    public void RewindEffects(float seconds)
    {
        // Beispiel: Setze Effekte zurück oder passe sie an
        if (thrustEffect != null && thrustEffect.isPlaying)
        {
            thrustEffect.Stop();
            thrustEffect.Play(); // Simuliere einen Neustart des Effekts
        }

        foreach (var fire in fireEffects)
        {
            if (fire != null && fire.isPlaying)
            {
                fire.Stop();
                fire.Play(); // Simuliere einen Neustart des Effekts
            }
        }

        Debug.Log($"Effekte wurden um {seconds} Sekunden zurückgesetzt.");
    }

    public void TriggerLegBreakEffect(Vector3 position, int legIndex)
    {
        if (legIndex < 0 || legIndex >= smallExplosionEffects.Length || legIndex >= fireEffects.Length)
        {
            Debug.LogError("Ungültiger Bein-Index für Effekte!");
            return;
        }

        // Kleine Explosion auslösen
        if (smallExplosionEffects[legIndex] != null)
        {
            var explosion = Instantiate(smallExplosionEffects[legIndex], position, Quaternion.identity);
            explosion.Play();
            Destroy(explosion.gameObject, explosion.main.duration); // Zerstöre das Partikelsystem nach Ablauf
        }

        // Feuer-Effekt dauerhaft aktivieren
        if (fireEffects[legIndex] != null && !fireActive[legIndex])
        {
            fireActive[legIndex] = true;
            var fire = Instantiate(fireEffects[legIndex], position, Quaternion.identity);
            fire.Play();
        }
    }

    public void ResetEffects()
    {
        // Stoppe alle Effekte
        if (thrustEffect != null) thrustEffect.Stop();
        if (bigExplosionEffect != null) bigExplosionEffect.Stop();

        foreach (var explosion in smallExplosionEffects)
        {
            if (explosion != null) explosion.Stop();
        }

        foreach (var fire in fireEffects)
        {
            if (fire != null) fire.Stop();
        }

        Debug.Log("Alle Effekte wurden zurückgesetzt.");
    }


    public void ReactivateEffects()
    {
        // Reaktiviere alle Effekte, falls sie nach einem Neustart benötigt werden
        if (thrustEffect != null && !thrustEffect.isPlaying)
        {
            thrustEffect.Play();
        }

        for (int i = 0; i < fireEffects.Length; i++)
        {
            if (fireActive[i] && fireEffects[i] != null && !fireEffects[i].isPlaying)
            {
                fireEffects[i].Play();
            }
        }

        Debug.Log("Effekte wurden reaktiviert.");
    }

    private void InitializeReferences()
    {
        // Finde die Sonde
        GameObject probe = GameObject.FindWithTag("Sonde");
        if (probe == null)
        {
            Debug.LogError("Sonde nicht gefunden! Effekte können nicht initialisiert werden.");
            return;
        }

        // Durchsuche die Kinder der Sonde
        foreach (Transform child in probe.GetComponentsInChildren<Transform>(true))
        {
            // Finde den Antriebseffekt
            if (thrustEffect == null && child.name.Trim() == "RocketExhaust")
            {
                thrustEffect = child.GetComponent<ParticleSystem>();
                if (thrustEffect != null)
                {
                    Debug.Log("Antriebseffekt gefunden: " + thrustEffect.name);
                }
            }

            // Finde den Explosionseffekt
            if (bigExplosionEffect == null && child.name.Trim() == "RocketExplosion")
            {
                bigExplosionEffect = child.GetComponent<ParticleSystem>();
                if (bigExplosionEffect != null)
                {
                    Debug.Log("Explosionseffekt gefunden: " + bigExplosionEffect.name);
                }
            }

            // Finde kleine Explosionseffekte
            if (child.name.StartsWith("SmallExplosion"))
            {
                int index;
                if (int.TryParse(child.name.Replace("SmallExplosion", "").Trim(), out index))
                {
                    if (smallExplosionEffects == null || smallExplosionEffects.Length <= index)
                    {
                        System.Array.Resize(ref smallExplosionEffects, index + 1);
                    }
                    smallExplosionEffects[index] = child.GetComponent<ParticleSystem>();
                    if (smallExplosionEffects[index] != null)
                    {
                        Debug.Log($"Kleine Explosionseffekt {index} gefunden: {child.name}");
                    }
                }
            }

            // Finde Feuer-Effekte
            if (child.name.StartsWith("TinyFlames"))
            {
                int index;
                if (int.TryParse(child.name.Replace("TinyFlames", "").Trim(), out index))
                {
                    if (fireEffects == null || fireEffects.Length <= index)
                    {
                        System.Array.Resize(ref fireEffects, index + 1);
                    }
                    fireEffects[index] = child.GetComponent<ParticleSystem>();
                    if (fireEffects[index] != null)
                    {
                        Debug.Log($"Feuer-Effekt {index} gefunden: {child.name}");
                    }
                }
            }
        }

        Debug.Log("FX-Referenzen wurden erfolgreich initialisiert.");
    }
}
