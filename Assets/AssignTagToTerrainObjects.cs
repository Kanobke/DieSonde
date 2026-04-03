// Bei der Herstellung dieses Programmiercodes wurde GitHub Copilot eingesetzt.
// Es wurde nur Detaillierte änderungen von mir, Erik Huschenbett, vorgenommen.

using UnityEngine;

public class AssignTagToTerrainObjects : MonoBehaviour
{
    void Start()
    {
        // Durchlaufe alle Objekte in der Szene
        GameObject[] allObjects = Object.FindObjectsByType<GameObject>(FindObjectsInactive.Include, FindObjectsSortMode.None);

        foreach (GameObject obj in allObjects)
        {
            // Überprüfe, ob der Name "Terrain" enthält
            if (obj.name.Contains("Terrain"))
            {
                // Weise das Tag "Terrain_Big" zu
                obj.tag = "Terrain_Big";
            }
        }

        // Entferne das Skript nach der Ausführung
        Destroy(this);
    }
}
