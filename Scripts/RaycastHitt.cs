using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class RaycastHitt : MonoBehaviour
{
    public Camera playerCamera;
    private float FireRate = 10f;
    private float timeBetweenNextshot;
    public float Damage = 20f;

    [Header("Ammo Management")]
    public int ammocount = 25;
    public int avilableammo = 100;
    public int maxAmmo = 25;
    public Animator reloadAnim;
    public Animator fireAnim;
    public ParticleSystem muzzleSpark;
    public GameObject impactEffect;

    public GameObject bloodEffect;

    void Start()
    {
        // Ensure the particle system is not playing at the start
        muzzleSpark.Stop();
    }

    void Update()
    {
        // Reload when pressing R or when ammo is empty
        if ((Input.GetKeyDown(KeyCode.R) && ammocount < maxAmmo && avilableammo > 0) || (ammocount <= 0 && avilableammo > 0))
        {
            StartCoroutine(Reload());
        }

        // Handle shooting
        if (Input.GetButton("Fire1") && Time.time >= timeBetweenNextshot && ammocount > 0)
        {
            timeBetweenNextshot = Time.time + 1f / FireRate;
            weaponShot();
        }
        else if (Input.GetButtonUp("Fire1") || ammocount <= 0)
        {
            // Stop the muzzle spark when the fire button is released or ammo is depleted
            muzzleSpark.Stop();
        }
    }

    void weaponShot()
    {
        ammocount--;

        fireAnim.SetTrigger("fire");

        if (!muzzleSpark.isPlaying)
        {
            muzzleSpark.Play();
        }

        RaycastHit hit;
        if (Physics.Raycast(playerCamera.transform.position, playerCamera.transform.forward, out hit))
        {
            if (hit.transform.CompareTag("Enemy"))
            {
                enemyhealth enemy = hit.transform.GetComponent<enemyhealth>();
                if (enemy != null)
                {
                    enemy.damage(Damage);
                }

                if (bloodEffect != null)
                {
                    GameObject blood = Instantiate(bloodEffect, hit.point + hit.normal * 0.01f, Quaternion.LookRotation(hit.normal));
                    Destroy(blood, 1f); // Destroy blood effect after 1 second
                }
            }
            else
            {
                if (impactEffect != null)
                {
                    GameObject impact = Instantiate(impactEffect, hit.point, Quaternion.LookRotation(hit.normal));
                    Destroy(impact, 2f);
                }
            }
        }
    }

    IEnumerator Reload()
    {
        reloadAnim.SetBool("reload", true);

        // Assuming your reload animation is 2 seconds long (adjust this value as needed)
        yield return new WaitForSeconds(2f);

        // Calculate the amount of ammo to reload
        int ammoToReload = Mathf.Min(maxAmmo - ammocount, avilableammo);

        // Reduce available ammo and increase the ammo count
        ammocount += ammoToReload;
        avilableammo -= ammoToReload;

        reloadAnim.SetBool("reload", false);
    }
}
