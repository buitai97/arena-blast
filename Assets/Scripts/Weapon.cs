using UnityEngine;
using StarterAssets;
using UnityEngine.InputSystem;
using TMPro;

public class Weapon : MonoBehaviour
{
    [SerializeField] float damage = 25f;
    [SerializeField] AudioClip shootSound;
    [SerializeField] int maxAmmo = 30;
    [SerializeField] float reloadTime = 1.5f;
    AudioSource audioSource;
    StarterAssetsInputs starterAssetsInputs;
    [SerializeField] int currentAmmo;
    private bool isReloading;
    [SerializeField] TextMeshProUGUI ammoText;

    void Awake()
    {
        starterAssetsInputs = GetComponentInParent<StarterAssetsInputs>();
        audioSource = GetComponent<AudioSource>();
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

        if (starterAssetsInputs.shoot)
        {
            Shoot();
            starterAssetsInputs.ShootInput(false);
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
            audioSource.PlayOneShot(shootSound);
            if (Physics.Raycast(
                Camera.main.transform.position,
                Camera.main.transform.forward,
                out RaycastHit hit,
                Mathf.Infinity))
            {
                // Apply dmg to enemy
                Health health = hit.collider.GetComponent<Health>();
                health?.TakeDamage(damage);
                Debug.Log(hit.collider.name);
            }
            currentAmmo --;
            UpdateAmmoUI();
        }
        else{
            // Reload automatically 
            Reload();
        }
    }

    private void Reload() 
    {
        if (!isReloading && currentAmmo < maxAmmo) {
            //Reload anim
            
            isReloading = true;

            // play reload sound

            Invoke("FinishReloading", reloadTime);
        }
    }

    private void FinishReloading() {
        currentAmmo = maxAmmo;
        isReloading = false;
        UpdateAmmoUI();
        // reset reload animation
    }

    void UpdateAmmoUI() {
        ammoText.text = currentAmmo + " / " + maxAmmo;
    }
}