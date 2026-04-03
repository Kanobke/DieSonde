// Bei der Herstellung dieses Programmiercodes wurde GitHub Copilot eingesetzt.
// Es wurde nur Detaillierte änderungen von mir, Erik Huschenbett, vorgenommen.

using UnityEngine;

public class CraterZoneManager : MonoBehaviour
{
    [SerializeField] private Transform[] craterRegions; // Die CraterRegionen
    [SerializeField] private Material borderMaterial; // Blau-transparentes Material für die Border
    [SerializeField] private Vector3 borderSize = new Vector3(10f, 10f, 10f); // Standardgröße der Border

    private void Start()
    {
        foreach (Transform craterRegion in craterRegions)
        {
            if (craterRegion != null)
            {
                CreateCraterBorder(craterRegion);
            }
        }
    }

    private void CreateCraterBorder(Transform craterRegion)
    {
        // Erstelle ein neues GameObject für die Border
        GameObject border = new GameObject("CraterBorder");
        border.transform.SetParent(craterRegion);
        border.transform.localPosition = Vector3.zero;
        border.transform.localRotation = Quaternion.identity;

        // Füge einen BoxCollider hinzu
        BoxCollider collider = border.AddComponent<BoxCollider>();
        collider.size = borderSize; // Setze die Größe der Border
        collider.isTrigger = true; // Trigger aktivieren

        // Füge das CraterBorder-Skript hinzu
        border.AddComponent<CraterBorder>();

        // Füge ein visuelles Element hinzu (MeshRenderer)
        MeshRenderer renderer = border.AddComponent<MeshRenderer>();
        renderer.material = borderMaterial;

        // Füge ein MeshFilter hinzu, um die Border sichtbar zu machen
        MeshFilter meshFilter = border.AddComponent<MeshFilter>();
        meshFilter.mesh = CreateCubeMesh();
    }

    private Mesh CreateCubeMesh()
    {
        // Erstelle ein einfaches Würfel-Mesh
        Mesh mesh = new Mesh();

        Vector3[] vertices = {
            new Vector3(-0.5f, -0.5f, -0.5f),
            new Vector3(0.5f, -0.5f, -0.5f),
            new Vector3(0.5f, 0.5f, -0.5f),
            new Vector3(-0.5f, 0.5f, -0.5f),
            new Vector3(-0.5f, -0.5f, 0.5f),
            new Vector3(0.5f, -0.5f, 0.5f),
            new Vector3(0.5f, 0.5f, 0.5f),
            new Vector3(-0.5f, 0.5f, 0.5f)
        };

        int[] triangles = {
            0, 2, 1, 0, 3, 2,
            4, 5, 6, 4, 6, 7,
            0, 1, 5, 0, 5, 4,
            2, 3, 7, 2, 7, 6,
            0, 4, 7, 0, 7, 3,
            1, 2, 6, 1, 6, 5
        };

        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();

        return mesh;
    }
}
