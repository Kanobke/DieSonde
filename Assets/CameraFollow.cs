// Bei der Herstellung dieses Programmiercodes wurde GitHub Copilot eingesetzt.
// Es wurde nur Detaillierte änderungen von mir, Erik Huschenbett, vorgenommen.

using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target; // Die Rakete, der die Kamera folgen soll
    public Vector3 offset = new Vector3(-19, 12, 12); // Position der Kamera relativ zur Rakete (unverändert)
    public float followSpeed = 5f; // Geschwindigkeit, mit der die Kamera der Rakete folgt
    public float rotationSpeed = 5f; // Ursprüngliche Geschwindigkeit, mit der die Kamera die Rotation anpasst
    public float mouseSensitivity = 1f; // Empfindlichkeit der Mausbewegung
    public float maxPitch = 20f; // Maximale vertikale Bewegung (oben/unten)

    private Vector3 currentVelocity; // Für SmoothDamp
    private float yaw = 0f; // Horizontale Rotation der Kamera
    private float pitch = 15f; // Vertikale Rotation der Kamera (angepasst für höhere Standardsicht)
    private bool isLocked = false; // Status, ob die Kamera "gelockt" ist

    void Start()
    {
        // Binde die FX-Instanz an die Kamera
        if (FX.Instance != null)
        {
            FX.Instance.AttachToCamera(transform);
        }
    }

    void LateUpdate()
    {
        if (target == null) return;

        // Begrenze die Mausbewegung nur für die vertikale Achse (Pitch)
        pitch = Mathf.Clamp(pitch, -maxPitch, maxPitch);

        // Berechne die neue Position der Kamera basierend auf der Rotation
        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0);
        transform.position = target.position + rotation * offset;

        // Kamera auf die Sonde ausrichten
        transform.LookAt(target);

        // Maussteuerung für die Kamera, wenn sie nicht gelockt ist
        if (!isLocked)
        {
            yaw += Input.GetAxis("Mouse X") * mouseSensitivity;
            pitch -= Input.GetAxis("Mouse Y") * mouseSensitivity;

            // Begrenze nur die vertikale Bewegung (Pitch)
            pitch = Mathf.Clamp(pitch, -maxPitch, maxPitch);
        }
    }
}
