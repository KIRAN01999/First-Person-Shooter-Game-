using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class enemyhealth : MonoBehaviour
{
    public float maxHealth = 100f;
    private float currentHealth;
    private Animator animator;
    private enemy enemyScript;
    private bool isDead = false;
    private Collider enemyCollider;
    private NavMeshAgent agent;

    void Start()
    {
        currentHealth = maxHealth;
        animator = GetComponent<Animator>();
        enemyScript = GetComponent<enemy>();
        enemyCollider = GetComponent<Collider>();
        agent = GetComponent<NavMeshAgent>();
    }

    public void damage(float amount)
    {
        if (isDead) return;

        currentHealth -= amount;
        Debug.Log("Enemy took damage! Current health: " + currentHealth);

        if (currentHealth <= 0f)
        {
            Die();
        }
    }

    void Die()
    {
        isDead = true;
        Debug.Log("Enemy died!");

        // Disable the enemy shooting/behavior
        if (enemyScript != null)
        {
            enemyScript.enabled = false;
        }

        // Stop audio and effects
        if (enemyScript != null)
        {
            if (enemyScript.muzzleFlash != null)
                enemyScript.muzzleFlash.Stop();
            if (enemyScript.gunAudio != null)
                enemyScript.gunAudio.Stop();
        }

        // Stop NavMeshAgent movement
        if (agent != null)
        {
            agent.isStopped = true;
            agent.enabled = false;
        }

        // Disable the collider so it doesn't collide with anything
        if (enemyCollider != null)
        {
            enemyCollider.enabled = false;
        }

        // Play death animation
        if (animator != null)
        {
            animator.SetTrigger("Die");
        }

        // Destroy after animation completes (adjust time to match your animation)
       // Destroy(gameObject, 3f);
    }
}
