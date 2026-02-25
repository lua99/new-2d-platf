using UnityEngine;
using UnityEngine.SceneManagement;


public class PlayerHealth : MonoBehaviour
{
    public int currentHealth, maxHealth, damageAmount;
    public GameObject damageEffect;

    public Healthbar healthbar;
   
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentHealth = maxHealth;
        healthbar.SetmaxHealth(currentHealth);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

  public void DealDamage()
    {
        Instantiate(damageEffect, transform.position, Quaternion.identity);

        currentHealth -= damageAmount;
        healthbar.SetHealth(currentHealth);

        if (currentHealth <= 0)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }

}
