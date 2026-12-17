using JetBrains.Annotations;
using System.Data.Common;
using UnityEngine;


/* C
 * 
 * 
 */
public abstract class AnimalBase : MonoBehaviour //this class has all the 'what' for all animals
{

    [SerializeField] protected float moveSpeed;
    [SerializeField] protected float giveUpTimer;
    [SerializeField] protected float animalHealth;
    //[SerializeField] protected float spawnRate; //moved to Spawn Manager
    protected WeatherManager weatherManager;

    public virtual void Start()
    {
        weatherManager = FindFirstObjectByType<WeatherManager>(); //findsout the WeatherManager
        if (weatherManager != null) //subscribes to weatherBroastcast
        {
            weatherManager.WeatherBroadcast += CheckWeather; //checks if has rain
        }

    }

    public abstract void Activity();
    public abstract void CheckWeather(bool isRaining);

    public virtual void OnDestroy()
    {
        if (weatherManager != null)
        {
            weatherManager.WeatherBroadcast -= CheckWeather;
        }
    }

}
public abstract class Enemy : AnimalBase , IDoDamage
    {
    public void DoDamage(BirdHealth bird, float amount)
    {
        bird.TakeDamage(amount);
    }

    public void DoDamageToNest(NestHealth nest, float amount)
    {
        nest.TakeDamage(amount);

        // Add extra functionality.
    }
    [SerializeField] protected float attackDamage;

        public abstract void TargetPlayer(); //chases player, Sab

    }