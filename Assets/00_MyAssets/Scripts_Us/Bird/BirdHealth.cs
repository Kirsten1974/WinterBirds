using System;
using Unity.FPS.Game;
using UnityEngine;
using UnityEngine.UI;

public class BirdHealth : MonoBehaviour
{
    public float birdMaxHealth = 100f;
    public float birdHealth;
    public event Action <bool> birdAlive; //event

    public float Width, Height;
    [SerializeField] private RectTransform healthBar;
    
    public void SetHealth(float health)
    {
        birdHealth = health;
        birdHealth = Mathf.Clamp(birdHealth, 0, birdMaxHealth);
        float newWidth = (birdHealth / birdMaxHealth) * Width;
        healthBar.sizeDelta = new Vector2(newWidth, Height);
    }

    private bool birdDead = false;
    private void Start()
    {
        birdHealth = birdMaxHealth;
    }

    public void TakeDamage(float amount) // this is for the cat's damage to the bird
    {
        if (birdDead == false)
        {
            birdHealth -= amount; // cat damages bird at a certain amount
        }
        if (birdHealth <= 0f)
        {
            birdHealth = 0f;
            birdDead = true;
            Debug.Log("The bird is dead!");
            Destroy(gameObject);

            //broadcast event
            birdAlive?.Invoke(false);
        }
        SetHealth(birdHealth);
    }
}
