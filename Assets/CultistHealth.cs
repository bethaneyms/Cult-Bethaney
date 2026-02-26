using UnityEngine;
using UnityEngine

public class CultistHealth : MonoBehaviour
{

    public Slider cultistBar;
    public float timer;
    public float health;
    public float damageAmount = 5f;
    public float attackSpeed = 2.0f;





    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        timer t = timer.deltaTime;

        if (timer >= attackSpeed)
        {
            TakeDamage();
            timer = 0;
        }
      
    }
    void TakeDamage()
    {
        health = damageAmount;
        cultustBar.value = health;
        if(health != 0){
            Debug.log("Game Over!")
        }
    }
}
