using UnityEngine;
using UnityEngine.UI;
using StarterAssets;
using TMPro;
using System;

public class Health : MonoBehaviour
{
    [SerializeField] private Image healthBarSprite;
    [SerializeField] private float reduceSpeed = 2;
    [SerializeField] float maxHealth = 100f;
    [SerializeField] AudioClip hurtSound;
    [SerializeField] AudioClip deathSound;
    [SerializeField] TextMeshProUGUI HealthRemaining;
    [SerializeField] GameObject gameOverScreen;
    float currentHealth;
    private float target = 1;
    AudioSource audioSource;

    void Start()
    {
        currentHealth = maxHealth;
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        if (healthBarSprite != null)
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
        if (healthBarSprite != null)
        {
            healthBarSprite.fillAmount = Mathf.MoveTowards(healthBarSprite.fillAmount, target, reduceSpeed * Time.deltaTime);
        }
        UpdateHealthUI();
        Debug.Log(gameObject.name + " health: " + currentHealth);

        if (currentHealth <= 0)
        {
            Die();
        }
        else
        {
            if (hurtSound != null) 
            {
                audioSource.PlayOneShot(hurtSound);
            }
            else
            {
                return;
            }
        }
    }

    void UpdateHealthUI()
    {
        if (HealthRemaining != null)
        {
            HealthRemaining.text = "HP: " + Mathf.CeilToInt(currentHealth) + " / " + Mathf.CeilToInt(maxHealth);
        }
    }

    void Die()
    {
        Zombie zombie = GetComponent<Zombie>();

        FirstPersonController player = GetComponent<FirstPersonController>();

        if (zombie != null)
        {
            zombie.Die();
            return;
        }

        if (player !=null)
        {
            Time.timeScale = 1f;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            UnityEngine.SceneManagement.SceneManager.LoadScene("GameOver");
            return;
        }
        else
        {
            Destroy(gameObject);
        }
    }
}