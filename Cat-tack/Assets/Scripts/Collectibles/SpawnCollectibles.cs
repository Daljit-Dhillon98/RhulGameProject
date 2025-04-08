using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnCollectibles : MonoBehaviour
{
    public GameObject Note; // The note Object to spawn
    public GameObject Key; // The key Object to spawn
    public GameObject Rock; // The rock Projectile to spawn
    public GameObject Bottle; // The bottle Projectile to spawn
    private int maxNotes = 3; // Maximum number of notes to spawn
    private int maxKeys = 9; // Maximum number of keys to spawn
    private int maxRockCollectibles = 5; // Maximum number of rocks to spawn
    private int maxBottleCollectibles = 5; // Maximum number of bottles to spawn

    // Fields regarding score collectibles
    public GameObject CommonCollectible; // The common score Collectible to spawn
    public GameObject RareCollectible; // The rare score Collectible to spawn
    public GameObject UltraCollectible; // The ultra score Collectible to spawn
    private int maxCommonCollectibles = 20; // Maximum number of common collectibles to spawn
    private int maxRareCollectibles = 10; // Maximum number of rare collectibles to spawn
    private int maxUltraCollectibles = 5; // Maximum number of ultra collectibles to spawn

    void Start()
    {
        // Find all spawn points with the note specific tag
        GameObject[] noteSpawnPoints = GameObject.FindGameObjectsWithTag("NoteSpawnPoint");

        // Find all spawn points with the key specific tag
        GameObject[] keySpawnPoints = GameObject.FindGameObjectsWithTag("KeySpawnPoint");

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

        // Collectible items grouped in one area for ease of reading

        // Find all spawn points with the score specific tag
        GameObject[] commonPoints = GameObject.FindGameObjectsWithTag("CommonPoint");

        // Shuffle the score spawn points to randomise selection
        List<GameObject> shuffledCommonPoints = new List<GameObject>(commonPoints);
        ShuffleList(shuffledCommonPoints);

        // Spawn objects at the first `score` spawn points
        for (int i = 0; i < maxCommonCollectibles && i < shuffledCommonPoints.Count; i++)
        {
            Instantiate(CommonCollectible, shuffledCommonPoints[i].transform.position, Quaternion.identity);
        }

        // Find all spawn points with the score specific tag
        GameObject[] rarePoints = GameObject.FindGameObjectsWithTag("RarePoint");

        // Shuffle the score spawn points to randomise selection
        List<GameObject> shuffledRarePoints = new List<GameObject>(rarePoints);
        ShuffleList(shuffledRarePoints);

        // Spawn objects at the first `score` spawn points
        for (int i = 0; i < maxRareCollectibles && i < shuffledRarePoints.Count; i++)
        {
            Instantiate(RareCollectible, shuffledRarePoints[i].transform.position, Quaternion.identity);
        }

        // Find all spawn points with the score specific tag
        GameObject[] ultraPoints = GameObject.FindGameObjectsWithTag("UltraPoint");

        // Shuffle the score spawn points to randomise selection
        List<GameObject> shuffledUltraPoints = new List<GameObject>(ultraPoints);
        ShuffleList(shuffledUltraPoints);

        // Spawn objects at the first `score` spawn points
        for (int i = 0; i < maxUltraCollectibles && i < shuffledUltraPoints.Count; i++)
        {
            Instantiate(UltraCollectible, shuffledUltraPoints[i].transform.position, Quaternion.identity);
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
