using System.Collections;
using UnityEngine;

public class Afterimage_Controller : MonoBehaviour
{
    public SkinnedMeshRenderer characterSkinnedMesh;
    public Transform playerTransform;
    public Material afterimageMaterial;
    public float fadeDuration = 0.5f;
    public float spawnDelay = 0.05f; // Adjust as needed

    public Color[] mainColors; // Define a list of colors in the inspector

    private bool canSpawnAfterimage = true;

    // Call this method to spawn afterimages
    public void SpawnAfterimage()
    {
        // Check if afterimages can be spawned
        if (canSpawnAfterimage)
        {
            // Create a snapshot of the character's mesh
            Mesh snapshotMesh = new Mesh();
            characterSkinnedMesh.BakeMesh(snapshotMesh);

            // Create a new GameObject for the afterimage
            GameObject afterimageObject = new GameObject("Afterimage");
            MeshFilter afterimageMeshFilter = afterimageObject.AddComponent<MeshFilter>();
            MeshRenderer afterimageMeshRenderer = afterimageObject.AddComponent<MeshRenderer>();

            // Assign the snapshot mesh to the afterimage GameObject
            afterimageMeshFilter.mesh = snapshotMesh;

            // Apply material to the afterimage GameObject
            afterimageMeshRenderer.material = afterimageMaterial;

            // Randomly select a main color from the defined list
            Color randomColor = mainColors[Random.Range(0, mainColors.Length)];
            afterimageMeshRenderer.material.color = randomColor;

            // Position and rotate the afterimage GameObject
            afterimageObject.transform.position = playerTransform.position - new Vector3(0,0.5f,0);
            afterimageObject.transform.rotation = playerTransform.rotation;

            // Optionally, animate or fade out the afterimage
            Destroy(afterimageObject, fadeDuration);

            // Start cooldown
            StartCoroutine(Cooldown());
        }
    }

    IEnumerator Cooldown()
    {
        // Prevent spawning afterimages for the specified cooldown duration
        canSpawnAfterimage = false;
        yield return new WaitForSeconds(spawnDelay);
        canSpawnAfterimage = true;
    }
}
