using StarterAssets;
using UnityEngine;
using UnityEngine.AI;
 
public class Zombie : MonoBehaviour
{
    FirstPersonController player;
    NavMeshAgent agent;
    Animator animator;
    Health playerHealth;

    [SerializeField] float attackRange = 4.0f;
    [SerializeField] float resumeChaseRange = 5.0f;
    [SerializeField] float attackCooldown = 1.5f;
    [SerializeField] float damage = 10;

    bool isAttacking = false;
    bool isRunning = false;
    bool isDead = false;
    float nextAttackTime = 0f;
 
    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();
    }
 
    void Start()
    {
        player = FindFirstObjectByType<FirstPersonController>();
        playerHealth = player.GetComponent<Health>();

        if (agent != null)
        {
            agent.stoppingDistance = attackRange * 0.8f;
        }

        animator.Play("Z_Idle", 0, 0f);
    }
 
    void Update()
    {
        if (isDead)
        {
            return;
        }
        float distance = Vector3.Distance(transform.position, player.transform.position);

        if (isAttacking && !isDead)
        {
            FacePlayer();

            //Stop zombie from jittering from run to attack to run animations
            if (distance > resumeChaseRange)
            {
                isAttacking = false;
                isRunning = true;

                agent.isStopped = false;
                agent.SetDestination(player.transform.position);

                animator.Play("Z_Run_InPlace", 0, 0f);
            }
            else if (Time.time >= nextAttackTime)
            {
                animator.Play("Z_Attack", 0, 0f);
                playerHealth?.TakeDamage(damage);
                Debug.Log("Zombie damaged player");
                nextAttackTime = Time.time + attackCooldown;
            }

            return;
        }

        if (distance <= attackRange)
        {
            isAttacking = true;
            isRunning = false;

            agent.isStopped = true;
            agent.ResetPath();

            FacePlayer();

            animator.Play("Z_Attack", 0, 0f);
            nextAttackTime = Time.time + attackCooldown;

            return;
        }

        agent.isStopped = false;
        agent.SetDestination(player.transform.position);

        if (!isRunning)
        {
            isRunning = true;
            animator.Play("Z_Run_InPlace", 0, 0f);
        }
    }

    //Makes the zombie look at the player to prevent zombie attack but it attacks the air
    void FacePlayer()
    {
        //Gets player position in 3D space
        Vector3 lookTarget = new Vector3(
            player.transform.position.x,
            transform.position.y,
            player.transform.position.z
        );
        //zombie now looks at the player
        transform.LookAt(lookTarget);
    }

    public void Die()
    {
        GetComponent<Collider>().enabled = false; 
        isDead = true;
        agent.isStopped = true;
        agent.ResetPath();

        animator.Play("Z_FallingBack", 0, 0f);

        Destroy(gameObject, 1.0f);
    }
}