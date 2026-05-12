using UnityEngine;
using UnityEngine.UI;
public class Health : MonoBehaviour
{
    [SerializeField] private Image healthBarSprite;
    [SerializeField] private float reduceSpeed = 2;
    [SerializeField] float maxHealth = 100f;
    float currentHealth;
    private float target = 1;
    void Start()
    {
        currentHealth = maxHealth;
    }
    void Update()
    {
        if (healthBarSprite!= null)
        {
            healthBarSprite.fillAmount = Mathf.MoveTowards(healthBarSprite.fillAmount, 
            target, 
            reduceSpeed * Time.deltaTime);
        }
    }
    public void TakeDamage(float amount)
    {
        currentHealth -= amount;
        target = currentHealth / maxHealth;
        healthBarSprite.fillAmount = Mathf.MoveTowards(healthBarSprite.fillAmount, target, reduceSpeed * Time.deltaTime);
        Debug.Log(gameObject.name + " health: " + currentHealth);
        if (currentHealth <= 0)
        {
            Die();
        }
    }
    void Die()
    {
        Zombie zombie = GetComponent<Zombie>();

        if (zombie != null)
        {
            zombie.Die();
        }
        else
        {
            Destroy(gameObject);
        }
    }
}