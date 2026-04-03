// Bei der Herstellung dieses Programmiercodes wurde GitHub Copilot eingesetzt.
// Es wurde nur Detaillierte änderungen von mir, Erik Huschenbett, vorgenommen.

using UnityEngine;
using System.Collections;

public class AsteroidSpawner : MonoBehaviour
{
    [SerializeField] private GameObject[] asteroids; // Array der 9 Asteroidenmodelle
    [SerializeField] private Transform[] craterRegions; // Die Kraterregionen
    [SerializeField] private float minHeight = 150f; // Minimale Höhe
    [SerializeField] private float maxHeight = 250f; // Maximale Höhe
    [SerializeField] private float minSpawnInterval = 1f; // Minimales Spawn-Intervall
    [SerializeField] private float maxSpawnInterval = 3f; // Maximales Spawn-Intervall
    [SerializeField] private int asteroidsPerWave = 5; // Anzahl der Asteroiden pro Welle

    private Transform activeCraterRegion; // Die momentan aktive Kraterregion
    private Coroutine spawnCoroutine; // Referenz zur laufenden Koroutine

    void OnEnable()
    {
        // Starte die Asteroiden-Spawning-Koroutine, wenn das GameObject aktiviert wird
        if (spawnCoroutine == null)
        {
            spawnCoroutine = StartCoroutine(SpawnAsteroids());
            Debug.Log("AsteroidSpawner aktiviert und Spawning gestartet.");
        }
    }

    void OnDisable()
    {
        // Stoppe die Asteroiden-Spawning-Koroutine, wenn das GameObject deaktiviert wird
        if (spawnCoroutine != null)
        {
            StopCoroutine(spawnCoroutine);
            spawnCoroutine = null;
            Debug.Log("AsteroidSpawner deaktiviert und Spawning gestoppt.");
        }
    }

    public void SetActiveCraterRegion(Transform craterRegion)
    {
        activeCraterRegion = craterRegion;
    }

    private IEnumerator SpawnAsteroids()
    {
        while (true)
        {
            // Warte eine zufällige Zeit zwischen minSpawnInterval und maxSpawnInterval
            float waitTime = Random.Range(minSpawnInterval, maxSpawnInterval);
            yield return new WaitForSeconds(waitTime);

            // Spawne mehrere Asteroiden in einer Welle
            if (activeCraterRegion != null)
            {
                for (int i = 0; i < asteroidsPerWave; i++)
                {
                    SpawnAsteroid();
                }
            }
        }
    }

    private void SpawnAsteroid()
    {
        if (asteroids.Length == 0 || activeCraterRegion == null) return;

        // Wähle ein zufälliges Asteroidenmodell
        int randomIndex = Random.Range(0, asteroids.Length);
        GameObject selectedAsteroid = asteroids[randomIndex];

        // Wähle eine zufällige Höhe
        float randomHeight = Random.Range(minHeight, maxHeight);

        // Berechne eine zufällige Startposition außerhalb der Kraterregion
        Vector3 craterPosition = activeCraterRegion.position;
        Vector3 randomStartPosition = new Vector3(
            craterPosition.x + Random.Range(-200f, 200f), // Zufällige X-Position
            randomHeight, // Zufällige Höhe
            craterPosition.z + Random.Range(-200f, 200f) // Zufällige Z-Position
        );

        // Instanziere den Asteroiden
        GameObject asteroidInstance = Instantiate(selectedAsteroid, randomStartPosition, Quaternion.identity);

        // Füge eine Bewegung hinzu (zufällige horizontale Richtung)
        Rigidbody rb = asteroidInstance.GetComponent<Rigidbody>();
        if (rb == null)
        {
            rb = asteroidInstance.AddComponent<Rigidbody>();
        }
        rb.useGravity = false; // Deaktiviere die Gravitation

        // Berechne eine zufällige Flugrichtung
        Vector3 randomDirection = new Vector3(
            Random.Range(-1f, 1f), // Zufällige X-Richtung
            Random.Range(-0.1f, -0.5f), // Leicht nach unten
            Random.Range(-1f, 1f) // Zufällige Z-Richtung
        ).normalized;

        // Erhöhe die Geschwindigkeit auf 50 m/s bis 80 m/s
        rb.linearVelocity = randomDirection * Random.Range(50f, 80f);

        // Füge einen Collider hinzu, falls nicht vorhanden
        Collider collider = asteroidInstance.GetComponent<Collider>();
        if (collider == null)
        {
            collider = asteroidInstance.AddComponent<SphereCollider>(); // Standardmäßig SphereCollider
        }

        // Füge die Kollisionserkennung hinzu
        asteroidInstance.AddComponent<AsteroidCollisionHandler>();

        // Aktiviere den Steam-Effekt
        ParticleSystem steamEffect = asteroidInstance.GetComponentInChildren<ParticleSystem>();
        if (steamEffect != null)
        {
            steamEffect.Play();
        }

        // Zerstöre den Asteroiden nach einer bestimmten Zeit
        Destroy(asteroidInstance, 10f);
    }

    // Innere Klasse für die Kollisionserkennung
    private class AsteroidCollisionHandler : MonoBehaviour
    {
        private const float maxImpactForce = 5000f; // Maximale Aufprallkraft

        private void OnCollisionEnter(Collision collision)
        {
            if (collision.gameObject.CompareTag("Sonde"))
            {
                Debug.Log("Asteroid hat die Sonde getroffen!");

                // Fester Kollisionwert für Asteroiden
                float totalImpactForce = 10000f;

                // Simuliere Explosion
                if (totalImpactForce > maxImpactForce)
                {
                    Debug.Log("Die Sonde explodiert durch die Kollision mit dem Asteroiden!");
                    LandingHandler landingHandler = collision.gameObject.GetComponent<LandingHandler>();
                    if (landingHandler != null)
                    {
                        landingHandler.TriggerBigExplosion();
                    }
                }

                // Zerstöre den Asteroiden
                Destroy(gameObject);
            }
        }
    }
}
