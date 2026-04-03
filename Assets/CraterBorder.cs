// Bei der Herstellung dieses Programmiercodes wurde GitHub Copilot eingesetzt.
// Es wurde nur Detaillierte änderungen von mir, Erik Huschenbett, vorgenommen.

using UnityEngine;
using System.Collections;

[RequireComponent(typeof(BoxCollider))]
public class CraterBorder : MonoBehaviour
{
    private BoxCollider boxCollider; // Umbenennung der Variablen

    private void Start()
    {
        // Stelle sicher, dass der Collider als Trigger fungiert
        boxCollider = GetComponent<BoxCollider>();
        boxCollider.isTrigger = true;

        // Collider direkt aktivieren
        boxCollider.enabled = true;
        Debug.Log("CraterBorder ist jetzt aktiv.");

        // Deaktiviere den MeshRenderer
        MeshRenderer meshRenderer = GetComponent<MeshRenderer>();
        if (meshRenderer != null)
        {
            meshRenderer.enabled = false;
            Debug.Log("MeshRenderer wurde deaktiviert.");
        }
    }

    public void TemporarilyDisable()
    {
        StartCoroutine(DisableForOneSecond());
    }

    private IEnumerator DisableForOneSecond()
    {
        gameObject.SetActive(false);
        yield return new WaitForSeconds(1f);
        gameObject.SetActive(true);
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Sonde")) // Überprüfe, ob die Sonde die Border verlässt
        {
            Debug.Log("Sonde hat die CraterBorder verlassen! Zerstörung wird ausgelöst.");

            // Zerstöre die Sonde
            LandingHandler landingHandler = other.GetComponent<LandingHandler>();
            if (landingHandler != null)
            {
                landingHandler.TriggerBigExplosion();
            }
            else
            {
                Destroy(other.gameObject); // Fallback, falls kein LandingHandler vorhanden ist
            }
        }
    }
}
