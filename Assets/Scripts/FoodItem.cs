using UnityEngine;
using UnityEngine.InputSystem;

public class FoodItem : MonoBehaviour
{
    [SerializeField] float hungerRestoreAmount = 30f;
    [SerializeField] float holdDuration = 1.5f;

    float holdTimer = 0f;
    bool playerInRange = false;
    Hunger playerHunger;

    void Start()
    {
        Debug.Log("[FoodItem] Spawned: " + gameObject.name + " | Restores: " + hungerRestoreAmount + " | Hold duration: " + holdDuration + "s");
    }

    void Update()
    {
        if (!playerInRange || playerHunger == null) return;

        if (Keyboard.current.eKey.isPressed)
        {
            holdTimer += Time.deltaTime;

            // log progress at 25/50/75% of hold so you can see it's registering
            float pct = holdTimer / holdDuration;
            if (pct >= 0.75f && pct - (Time.deltaTime / holdDuration) < 0.75f)
                Debug.Log("[FoodItem] Eating " + gameObject.name + "... 75%");
            else if (pct >= 0.50f && pct - (Time.deltaTime / holdDuration) < 0.50f)
                Debug.Log("[FoodItem] Eating " + gameObject.name + "... 50%");
            else if (pct >= 0.25f && pct - (Time.deltaTime / holdDuration) < 0.25f)
                Debug.Log("[FoodItem] Eating " + gameObject.name + "... 25%");

            if (holdTimer >= holdDuration)
            {
                Debug.Log("[FoodItem] Consumed " + gameObject.name + " — calling Replenish(" + hungerRestoreAmount + ")");
                playerHunger.Replenish(hungerRestoreAmount);
                Destroy(gameObject);
            }
        }
        else if (holdTimer > 0f)
        {
            Debug.Log("[FoodItem] E released early, resetting hold timer. Was at " + holdTimer.ToString("F2") + "s / " + holdDuration + "s");
            holdTimer = 0f;
        }
    }

    void OnTriggerEnter(Collider other)
    {
        Hunger h = other.GetComponent<Hunger>();
        if (h != null)
        {
            playerHunger = h;
            playerInRange = true;
            Debug.Log("[FoodItem] Player entered range of " + gameObject.name + " — hold E to eat");
        }
        else
        {
            Debug.Log("[FoodItem] Something entered trigger but has no Hunger component: " + other.gameObject.name);
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.GetComponent<Hunger>() != null)
        {
            Debug.Log("[FoodItem] Player left range of " + gameObject.name);
            playerHunger = null;
            playerInRange = false;
            holdTimer = 0f;
        }
    }
}