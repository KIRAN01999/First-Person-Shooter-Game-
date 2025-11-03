using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class enemy : MonoBehaviour
{

    [Header("Enemy Settings")]
    public NavMeshAgent enemyAgent;
    public Transform pointA;
    public Transform pointB;
    public Transform player;
    public LayerMask playerLayer;

    [Header("Enemy Movement")]
    public float enemySpeed = 3.5f;
    public float detectionRadius = 5f;
    private Transform currentTarget;
    private bool isFollowingPlayer = false;

    [Header("Enemy Damage")]
    public int damagePerShot = 1;
    public float shootInterval = 3f; // Time between shots
    private float shootTimer = 0f;

    public AudioSource gunAudio;
    public ParticleSystem muzzleFlash;
    private Animator animator;

   
    

    private void Awake()
    {
        enemyAgent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();
        currentTarget = pointA; // Start by moving to point A
        enemyAgent.speed = enemySpeed;
    }

    private void Update()
    {
        DetectPlayer();

        if (isFollowingPlayer)
        {
            FollowPlayer();
            animator.SetBool("isFiring", true);
            if (!muzzleFlash.isPlaying)
            {
                muzzleFlash.Play();
            }
            if (!gunAudio.isPlaying)
                gunAudio.Play();

            shootTimer -= Time.deltaTime;
            if (shootTimer <= 0f)
            {
                ShootPlayer();
                shootTimer = shootInterval;
            }
        }
        else
        {
            PatrolBetweenPoints();
            animator.SetBool("isFiring", false);

            if (muzzleFlash.isPlaying)
            {
                muzzleFlash.Stop();
            }

            if (gunAudio.isPlaying)
                gunAudio.Stop();
            shootTimer = 0f;
        }

    }

    private void DetectPlayer()
    {
        // Check if the player is within detection radius
        Collider[] playersInRange = Physics.OverlapSphere(transform.position, detectionRadius, playerLayer);
        isFollowingPlayer = playersInRange.Length > 0;
    }

    private void PatrolBetweenPoints()
    {
        // Set destination to the current target
        enemyAgent.SetDestination(currentTarget.position);

        // Check if the enemy has reached the current target
        if (Vector3.Distance(transform.position, currentTarget.position) < 1f)
        {
            // Switch target
            currentTarget = currentTarget == pointA ? pointB : pointA;
        }
    }

    private void FollowPlayer()
    {
        if (player != null)
        {
            enemyAgent.SetDestination(player.position);

           
        }
    }
    private void ShootPlayer()
    {
        if (player != null)
        {
            // Get the PlayerHealth component and apply damage
            PlayerHealth playerHealth = player.GetComponent<PlayerHealth>();
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(damagePerShot);
                
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        // Visualize the detection radius in the Scene view
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);
    }
   
}
