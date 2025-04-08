using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnCollectibles : MonoBehaviour
{
    public GameObject Note; // The note Object to spawn
    public GameObject Key; // The key Object to spawn
    public GameObject ScoreCollectible; // The score Collectible to spawn
    public GameObject Rock; // The rock Projectile to spawn
    public GameObject Bottle; // The bottle Projectile to spawn
    private int maxNotes = 3; // Maximum number of notes to spawn
    private int maxKeys = 9; // Maximum number of keys to spawn
    private int maxScoreCollectibles = 5; // Maximum number of collectibles to spawn
    private int maxRockCollectibles = 5; // Maximum number of rocks to spawn
    private int maxBottleCollectibles = 5; // Maximum number of bottles to spawn

    void Start()
    {
        // Find all spawn points with the note specific tag
        GameObject[] noteSpawnPoints = GameObject.FindGameObjectsWithTag("NoteSpawnPoint");

        // Find all spawn points with the key specific tag
        GameObject[] keySpawnPoints = GameObject.FindGameObjectsWithTag("KeySpawnPoint");

        // Find all spawn points with the score specific tag
        GameObject[] scorePoints = GameObject.FindGameObjectsWithTag("ScoreSpawnPoint");

        // Find all spawn points with the rock specific tag
        GameObject[] rockPoints = GameObject.FindGameObjectsWithTag("RockSpawnPoint");

        // Find all spawn points with the bottle specific tag
        GameObject[] bottlePoints = GameObject.FindGameObjectsWithTag("BottleSpawnPoint");

        // Shuffle the note spawn points to randomise selection
        List<GameObject> shuffledNoteSpawnPoints = new List<GameObject>(noteSpawnPoints);
        ShuffleList(shuffledNoteSpawnPoints);

        // Shuffle the key spawn points to randomise selection
        List<GameObject> shuffledKeySpawnPoints = new List<GameObject>(keySpawnPoints);
        ShuffleList(shuffledKeySpawnPoints);

        // Shuffle the score spawn points to randomise selection
        List<GameObject> shuffledScorePoints = new List<GameObject>(scorePoints);
        ShuffleList(shuffledScorePoints);

        // Shuffle the rock spawn points to randomise selection
        List<GameObject> shuffledRockPoints = new List<GameObject>(rockPoints);
        ShuffleList(shuffledRockPoints);

        // Shuffle the bottle spawn points to randomise selection
        List<GameObject> shuffledBottlePoints = new List<GameObject>(bottlePoints);
        ShuffleList(shuffledBottlePoints);

        // Spawn objects at the first `maxNotes` spawn points
        for (int i = 0; i < maxNotes && i < shuffledNoteSpawnPoints.Count; i++)
        {
            Instantiate(Note, shuffledNoteSpawnPoints[i].transform.position, Quaternion.identity);
        }

        // Spawn objects at the first `maxKeys` spawn points
        for (int j = 0; j < maxKeys && j < shuffledKeySpawnPoints.Count; j++)
        {
            Instantiate(Key, shuffledKeySpawnPoints[j].transform.position, Quaternion.identity);
        }

        // Spawn objects at the first `score` spawn points
        for (int i = 0; i < maxScoreCollectibles && i < shuffledScorePoints.Count; i++)
        {
            Instantiate(ScoreCollectible, shuffledScorePoints[i].transform.position, Quaternion.identity);
        }

        // Spawn objects at the first `rock` spawn points
        for (int i = 0; i < maxRockCollectibles && i < shuffledRockPoints.Count; i++)
        {
            Instantiate(Rock, shuffledRockPoints[i].transform.position, Quaternion.identity);
        }

        // Spawn objects at the first `bottle` spawn points
        for (int i = 0; i < maxBottleCollectibles && i < shuffledBottlePoints.Count; i++)
        {
            Instantiate(Bottle, shuffledBottlePoints[i].transform.position, Quaternion.identity);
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
