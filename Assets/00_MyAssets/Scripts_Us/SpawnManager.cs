using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    /*Need to fix:
     * -berries are spawning everywhere, only want them on bushes
     * -cats spawning underground?  That's so orange
     * -hard coded values, land range prefabs could be expanded when all works well.
     *      for now they help us quickly check how things are working
     * -Insects spawn and continue their individual 'ring around the rosie' dance around the lake
    */

    [Header("Land Spawn Area")] //landrange
    [SerializeField] int landXRange = 20;
    [SerializeField] int landZRange = 20;

    [Header("Prefabs")]
    //nutrition and enemey Settings
    //as recommended in Junior Programmer
    public GameObject[] nutritionPrefabs; //allows us to add nutrition prefabs, berries everywhere! (need to fix)
    public GameObject[] enemyPrefabs; //allows us to add enemy prefabs to array
    public GameObject[] nestPrefabs;
    //Get info from Weather manager
    [Header("Weather Info")]
    [SerializeField] private WeatherManager weatherManager; //gets info from Weather



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        weatherManager = FindFirstObjectByType<WeatherManager>(); //communicates with WeatherManager
        InvokeRepeating(nameof(SpawnEnemy), 1, 5);  // previously InvokeRepeating("SpawnEnemy", 2, 10);
        InvokeRepeating(nameof(SpawnNutrition), 1, 5);  // previously InvokeRepeating("SpawnNutrition", 2, 10);
    }

    // Update is called once per frame
    /*void Update()
    {

        //random range for all nutrition prefabs
        //int nutritionIndex = Random.Range(0, nutritionPrefabs.Length);
        //random range for all nutrition prefabs
        //int enemyIndex = Random.Range(0, enemyPrefabs.Length); <-this is used in the SpawnEnemy, doesn't need to be here = makes Update() unused, could be taken out completely



        // changed to "invoke" in start
        // Instantiate(enemyPrefabs[enemyIndex]); //spawns enemies

    }*/




    public void SpawnEnemy()
    {


        //Randomly generates enemy index and spawn position
        if (weatherManager.isRaining == false) // added this, so that cats only get spawned when its not raining
        {
            int enemyIndex = Random.Range(0, enemyPrefabs.Length);
            Vector3 spawnPos = new Vector3(Random.Range(-landXRange, landXRange), 3, Random.Range(-landZRange, landZRange));

            Instantiate(enemyPrefabs[enemyIndex], spawnPos, enemyPrefabs[enemyIndex].transform.rotation);
        }
    }

    public void SpawnNutrition()
    {

        //Randomly generates enemy index and spawn position
        int nutritionIndex = Random.Range(0, nutritionPrefabs.Length);
        Vector3 spawnPos = new Vector3(Random.Range(-landXRange, landXRange), 3, Random.Range(-landZRange, landZRange));

        Instantiate(nutritionPrefabs[nutritionIndex], spawnPos, nutritionPrefabs[nutritionIndex].transform.rotation);
    }

    public void SpawnSticks()
    {


        //Randomly generates sticks or other future materials
        {
            int nestIndex = Random.Range(0, nestPrefabs.Length);
            Vector3 spawnPos = new Vector3(Random.Range(-landXRange, landXRange), 3, Random.Range(-landZRange, landZRange));

            Instantiate(nestPrefabs[nestIndex], spawnPos, nestPrefabs[nestIndex].transform.rotation);
        }
    }
}
