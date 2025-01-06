using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnCollectibles : MonoBehaviour
{
    public GameObject Note; // The GameObject to spawn
    private int maxNotes = 3; // Maximum number of objects to spawn

    void Start()
    {
        // Find all spawn points with the note specific tag
        GameObject[] noteSpawnPoints = GameObject.FindGameObjectsWithTag("NoteSpawnPoint");

        // Shuffle the note spawn points to randomize selection
        List<GameObject> shuffledNoteSpawnPoints = new List<GameObject>(noteSpawnPoints);
        ShuffleList(shuffledNoteSpawnPoints);

        // Spawn objects at the first `maxNotes` spawn points
        for (int i = 0; i < maxNotes && i < shuffledNoteSpawnPoints.Count; i++)
        {
            Instantiate(Note, shuffledNoteSpawnPoints[i].transform.position, Quaternion.identity);
        }
    }

    // Utility method to shuffle a list (Fisher-Yates Shuffle)
    private void ShuffleList(List<GameObject> list)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int randomIndex = Random.Range(0, i + 1);
            GameObject temp = list[i];
            list[i] = list[randomIndex];
            list[randomIndex] = temp;
        }
    }
}
