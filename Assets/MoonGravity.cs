// Bei der Herstellung dieses Programmiercodes wurde GitHub Copilot eingesetzt.
// Es wurde nur Detaillierte änderungen von mir, Erik Huschenbett, vorgenommen.

using UnityEngine;

public class CustomGravity : MonoBehaviour
{
    public Vector3 gravity = new Vector3(0, -1.62f, 0); // Mondgravitation (1,62 m/s² nach unten)
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        if (rb == null)
        {
            Debug.LogError("Rigidbody fehlt! Bitte Rigidbody-Komponente hinzufügen.");
        }
    }

    void FixedUpdate()
    {
        if (rb != null)
        {
            // Benutzerdefinierte Gravitation anwenden
            rb.AddForce(gravity, ForceMode.Acceleration);
        }
    }
}


