using UnityEngine;
namespace AH2715
{

    public class CollectItem : MonoBehaviour, ICollectible
    {
        [SerializeField] ItemType itemType;
        CollectionManager count;
        void Start()
        {
            count = FindFirstObjectByType<CollectionManager>();
        }
       

        public void Collect()
        {
            count.AddItem(itemType);
           Destroy(gameObject);
        }
    }
    public enum ItemType 
    {
        Stick,
        RedBerry,
        BlueBerry,
        BlackFly,
        Worm,


           
    }
}