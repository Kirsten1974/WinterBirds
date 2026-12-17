using System;
using System.Diagnostics.Tracing;
using UnityEngine;

public class WeatherManager : MonoBehaviour
{
    [Header ("Sun stuff")]//SunStuff
    //public GameObject sunPrefab;
    public Transform sun; //if rotation range = x-xxy, cat leaves else stays around
    public bool day; //public because needs to be accessible to other scripts (eg - cats)

    [Header("Rain stuff")]//Rain
    [SerializeField] public static float rainShower = 1.0f;
    [SerializeField] private int weather;
    [SerializeField] public bool isRaining; //public because needs to be accessible to other scripts (eg - cats) //K: Changed it to ""public" (was private), so that Spawnmanager/SpawnEnemy can use the information
    [SerializeField] private GameObject rainPrefab;

    public event Action<bool> WeatherBroadcast;


#if UNITY_EDITOR

    [ContextMenu("Testing Rain")]

    private void TestRain()
    {
        isRaining = true;
        WeatherBroadcast?.Invoke(isRaining);
        Debug.Log("Testing rain");
    }
#endif


    void Start()
    {
        //InvokeRepeating("SetRaining", 2f, 5f); //spawns rain every 5 second
        InvokeRepeating(nameof(SetRaining), 2f, 15f); //'nameof' shown to us by Sami
    }
    

    // Update is called once per frame
    void FixedUpdate()
    {
        EffectTimeOfDay();
        //if (IsRaining()) SpawnRain();
        if (isRaining) SpawnRain(); 
    }

    /*
    public bool IsRaining() //is it raining, yes or no?
    {
        if (weather == 0)
        {
            //isRain = false; //no showers
            Debug.Log("It isn't raining");
            return false;
        }
        else
        {
            //isRain = true; //rain shower;
            Debug.Log("It IS raining");         //removed spawn rain
            return true;
        }
    }
    */

    public void SetRaining()  //is it raining? yes or no? //if (WeatherManager.isRaining)
    {
        weather = UnityEngine.Random.Range(0, 2);

        if (weather == 0) { 
            isRaining = false; 
            Debug.Log("Weather:  Not raining");
            WeatherBroadcast?.Invoke(false);
        }
        else { 
            isRaining = true; 
            Debug.Log("Weather: Raining"); 
            WeatherBroadcast?.Invoke(true);}
        }
    void SpawnRain()
    {
        float xArea = 40f;
        float zArea = 40f;
        float yArea = 40f;       
        
        Vector3 spawnPos = new Vector3(UnityEngine.Random.Range(-xArea, xArea), yArea, UnityEngine.Random.Range(-zArea, zArea));

        if (isRaining)
        {
            Instantiate(rainPrefab, spawnPos, rainPrefab.transform.rotation);
        }
        else {Destroy(rainPrefab); }
        
    }
    public bool EffectTimeOfDay() //day or night
    {
        float sunRotation = sun.eulerAngles.x;             //AI helped with this part, didn't know, what euler.Angles are and such

        //Debug.Log("Sun is at " + sunRotation);           //removed because works
        if (sunRotation > 160 && sunRotation < 359)
        {
            day = false; //it is night
            return day;
        }
        else
        {
            day = true; //it is day
            return day;
        }


        
    }


    }
