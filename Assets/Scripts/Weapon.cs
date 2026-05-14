using UnityEngine;
using StarterAssets;
using UnityEngine.InputSystem;
using TMPro;
using System.Collections;

public class Weapon : MonoBehaviour
{
    [SerializeField] float damage = 25f;
    [SerializeField] AudioClip shootSound;
    [SerializeField] int maxAmmo = 30;
    [SerializeField] float reloadTime = 1.5f;
    public AudioSource audioSource;
    StarterAssetsInputs starterAssetsInputs;
    [SerializeField] int currentAmmo;
    private bool isReloading;
    [SerializeField] TextMeshProUGUI ammoText;
    [SerializeField] float bulletRange = 100f;
    [SerializeField] float fireRate = 0.5f;
    [SerializeField] ParticleSystem muzzleFlash;
    [SerializeField] GameObject bulletHolePrefab;
    [SerializeField] Transform bulletHoleContainer;
    [SerializeField] float destroyDelay = 10f;
    Animator animator;
    Ray currentRay;
    RaycastHit currentHit;
    float nextFireTime = 0f;

    void Awake()
    {
        starterAssetsInputs = GetComponentInParent<StarterAssetsInputs>();
        audioSource = gameObject.AddComponent<AudioSource>();
        animator = GetComponent<Animator>();
    }

    void Start()
    {
        currentAmmo = maxAmmo;
        UpdateAmmoUI();
    }

    void Update()
    {
        if (isReloading)
            return;

        if (Mouse.current.leftButton.isPressed && Time.time >= nextFireTime)
        {
            Shoot();
            nextFireTime = Time.time + fireRate;
        }

        if (Keyboard.current.rKey.wasPressedThisFrame && currentAmmo < maxAmmo)
        {
            Reload();
        }
    }

    private void Shoot()
    {


        if (currentAmmo > 0)
        {
            if (muzzleFlash)
            {
                muzzleFlash.Play();
            }

            animator.SetTrigger("Shoot");
            if (audioSource && shootSound)
            {
                Debug.Log("Playing shoot sound");
                audioSource.PlayOneShot(shootSound, 0.1f);
            }
            Ray ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());
            if (Physics.Raycast(
                Camera.main.transform.position,
                Camera.main.transform.forward,
                out RaycastHit hit,
                bulletRange))
            {
                if (hit.collider.gameObject.layer == LayerMask.NameToLayer("Environment"))
                {
                    SpawnBulletHole(hit, ray);
                }

                // Apply dmg to enemy
                Health health = hit.collider.GetComponent<Health>();
                if (health != null)
                {
                    FirstPersonController player = hit.collider.GetComponent<FirstPersonController>();
                    if (player == null)
                    {
                        health?.TakeDamage(damage);
                        Debug.Log(hit.collider.name);
                    }
                }
            }
            currentAmmo--;
            UpdateAmmoUI();
        }
        else
        {
            // Reload automatically 
            Debug.Log("Out of ammo! Press R to reload.");
            return;
        }
    }

    void SpawnBulletHole(RaycastHit hit, Ray ray)
    {

        Vector3 spawnPosition = hit.point + hit.normal * 0.02f;

        // Make the bullet hole face the surface
        Quaternion targetRotation = Quaternion.LookRotation(-hit.normal);

        GameObject spawnedObject = Instantiate(bulletHolePrefab, spawnPosition, targetRotation);

        // Random rotation for variation
        spawnedObject.transform.Rotate(Vector3.forward, Random.Range(0f, 360f));

        if (bulletHoleContainer != null)
        {
            spawnedObject.transform.SetParent(bulletHoleContainer.transform);
        }

        Destroy(spawnedObject, destroyDelay);
    }

    private void Reload()
    {
        if (!isReloading && currentAmmo < maxAmmo)
        {
            StartCoroutine(ReloadCoroutine());
        }
    }

    IEnumerator ReloadCoroutine()
    {
        isReloading = true;

        animator.SetTrigger("Reload");

        yield return new WaitForSeconds(reloadTime);

        currentAmmo = maxAmmo;
        isReloading = false;

        UpdateAmmoUI();
    }

    private void ReloadDone()
    {
        currentAmmo = maxAmmo;
        isReloading = false;
        UpdateAmmoUI();
    }

    void UpdateAmmoUI()
    {
        ammoText.text = currentAmmo + " / " + maxAmmo;
    }
}