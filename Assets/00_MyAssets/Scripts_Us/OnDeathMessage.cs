using UnityEngine;
using UnityEngine.SceneManagement;

public class OnDeathMessage : MonoBehaviour
{
    protected BirdHealth birdNotAlive;
    [SerializeField] GameObject OnDeathUI;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public virtual void Start()
    {
        //get the info
        birdNotAlive = FindFirstObjectByType<BirdHealth>(); //findsout the BirdHealth
        //subscribe
        if (birdNotAlive != null) //If there are prescribed conditions...which there are
        {
            birdNotAlive.birdAlive += BirdAliveCheck; //subscribes for broadcast
        }
    }

    // Update is called once per frame
    public void BirdAliveCheck(bool birdAlive)
    {
        if (!birdAlive)
        {
            OnDeathUI.SetActive(true);
            Debug.Log("Bird has died - this is the message"); 
        }
    }

    public void ResetGame()
    {
        SceneManager.LoadScene("WinterBirdsScene_0Main");
    }
}