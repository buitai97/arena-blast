using UnityEngine;
using StarterAssets;

public class Weapon : MonoBehaviour
{
    [SerializeField] float damage = 25f;
    [SerializeField] AudioClip shootSound;
    AudioSource audioSource;
    StarterAssetsInputs starterAssetsInputs;

    void Awake()
    {
        starterAssetsInputs = GetComponentInParent<StarterAssetsInputs>();
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        if (starterAssetsInputs.shoot)
        {
            audioSource.PlayOneShot(shootSound);

            RaycastHit hit;
            if (Physics.Raycast(
                Camera.main.transform.position,
                Camera.main.transform.forward,
                out hit,
                Mathf.Infinity))
            {
                Health health = hit.collider.GetComponent<Health>();
                if (health != null)
                {
                    health.TakeDamage(damage);
                }
                Debug.Log(hit.collider.name);
            }
            starterAssetsInputs.ShootInput(false);
        }
    }
}