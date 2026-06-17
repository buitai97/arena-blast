using UnityEngine;
using StarterAssets;

public class Hunger : MonoBehaviour
{
    [SerializeField] float maxHunger = 100f;
    [SerializeField] float hungerDrainRate = 0.5f;
    [SerializeField] float healthDrainRate = 5f;

    [SerializeField] float speedAt75 = 0.85f;
    [SerializeField] float speedAt50 = 0.65f;
    [SerializeField] float speedAt25 = 0.40f;

    float currentHunger;
    Health health;
    FirstPersonController fpc;

    float originalMoveSpeed;
    float originalSprintSpeed;

    float lastThresholdLogged = -1f;
    float lastStarvingLog = 0f;

    void Start()
    {
        currentHunger = maxHunger;

        health = GetComponent<Health>();
        fpc = GetComponent<FirstPersonController>();

        if (health == null) Debug.LogWarning("[Hunger] No Health component found on " + gameObject.name);
        if (fpc == null) Debug.LogWarning("[Hunger] No FirstPersonController found on " + gameObject.name);

        if (fpc != null)
        {
            originalMoveSpeed = fpc.MoveSpeed;
            originalSprintSpeed = fpc.SprintSpeed;
            Debug.Log("[Hunger] Original speeds cached — MoveSpeed: " + originalMoveSpeed + ", SprintSpeed: " + originalSprintSpeed);
        }

        Debug.Log("[Hunger] Initialized. Max hunger: " + maxHunger);
    }

    void Update()
    {
        DrainHunger();
        UpdateSpeedPenalty();
    }

    void DrainHunger()
    {
        if (currentHunger > 0)
        {
            currentHunger -= hungerDrainRate * Time.deltaTime;
            currentHunger = Mathf.Max(currentHunger, 0f);

            float pct = currentHunger / maxHunger;

            // log once when crossing each threshold
            if (pct <= 0.25f && lastThresholdLogged != 0.25f)
            {
                lastThresholdLogged = 0.25f;
                Debug.Log("[Hunger] Hit 25% hunger — heavy speed penalty applied. Current: " + currentHunger.ToString("F1"));
            }
            else if (pct <= 0.50f && lastThresholdLogged != 0.50f)
            {
                lastThresholdLogged = 0.50f;
                Debug.Log("[Hunger] Hit 50% hunger — medium speed penalty applied. Current: " + currentHunger.ToString("F1"));
            }
            else if (pct <= 0.75f && lastThresholdLogged != 0.75f)
            {
                lastThresholdLogged = 0.75f;
                Debug.Log("[Hunger] Hit 75% hunger — light speed penalty applied. Current: " + currentHunger.ToString("F1"));
            }
        }
        else
        {
            // log starving message every 3 seconds so it doesn't spam
            if (Time.time >= lastStarvingLog + 3f)
            {
                Debug.LogWarning("[Hunger] Starving! Draining health at " + healthDrainRate + "/sec");
                lastStarvingLog = Time.time;
            }

            health?.TakeDamage(healthDrainRate * Time.deltaTime);
        }
    }

    void UpdateSpeedPenalty()
    {
        if (fpc == null) return;

        float pct = currentHunger / maxHunger;
        float multiplier;

        if (pct <= 0.25f)
            multiplier = speedAt25;
        else if (pct <= 0.50f)
            multiplier = speedAt50;
        else if (pct <= 0.75f)
            multiplier = speedAt75;
        else
            multiplier = 1f;

        fpc.MoveSpeed = originalMoveSpeed * multiplier;
        fpc.SprintSpeed = originalSprintSpeed * multiplier;
    }

    public void Replenish(float amount)
    {
        float before = currentHunger;
        currentHunger = Mathf.Min(currentHunger + amount, maxHunger);
        Debug.Log("[Hunger] Replenished " + amount + " hunger. " + before.ToString("F1") + " -> " + currentHunger.ToString("F1"));

        // reset threshold tracker so penalties re-log if hunger drops again
        lastThresholdLogged = -1f;
    }
}