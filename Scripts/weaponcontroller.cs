using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class weaponcontroller : MonoBehaviour
{
    public GameObject[] weapons;
    private int currentWeaponIndex = 0;

    [Header("Weapon Sounds")]
    public AudioSource gunAudioSource;
    [Tooltip("Order: UMP9, M416, Pistol, AKM")]
    public AudioClip[] gunSounds;
    [Tooltip("Order: UMP9, M416, Pistol, AKM")]
    public AudioClip[] reloadSounds;

    // Sound control variables
    private bool isFiring = false;
    private float baseSoundVolume = 1f;
    public GameObject[] weaponImages;

    void Awake()
    {
        // Initialize audio source settings in Awake before Start
        if (gunAudioSource != null)
        {
            gunAudioSource.loop = false; // Set to false initially
            gunAudioSource.playOnAwake = false;
            gunAudioSource.Stop();
            gunAudioSource.volume = baseSoundVolume;
            gunAudioSource.clip = null; // Clear any assigned clip
        }
    }
    void Start()
    {
        if (gunAudioSource != null && gunAudioSource.isPlaying)
        {
            gunAudioSource.Stop();
        }
        // Initialize weapons
        for (int i = 0; i < weapons.Length; i++)
        {
            if (i == currentWeaponIndex)
                ActivateWeapon(i);
            else
                DeactivateWeapon(i);
        }

        // Initialize audio source settings
        InitializeAudioSource();
    }

    void Update()
    {
        // Weapon switching
        if (Input.GetKeyDown(KeyCode.Alpha1)) SwitchWeapon(0);      // UMP9
        else if (Input.GetKeyDown(KeyCode.Alpha2)) SwitchWeapon(1); // M416
        else if (Input.GetKeyDown(KeyCode.Alpha3)) SwitchWeapon(2); // Pistol
        else if (Input.GetKeyDown(KeyCode.Alpha4)) SwitchWeapon(3); // AKM

        // Handle firing sound
        if (Input.GetMouseButtonDown(0))
        {
            StartFiring();
        }
        else if (Input.GetMouseButtonUp(0))
        {
            StopFiring();
        }

        // Handle reload sound
        if (Input.GetKeyDown(KeyCode.R))
        {
            PlayReloadSound();
        }
    }

    void StartFiring()
    {
        if (!isFiring && gunAudioSource != null && currentWeaponIndex < gunSounds.Length && gunSounds[currentWeaponIndex] != null)
        {
            gunAudioSource.loop = true; // Only set to true when actually firing
            isFiring = true;
            gunAudioSource.clip = gunSounds[currentWeaponIndex];
            gunAudioSource.Play();
        }
    }

    void StopFiring()
    {
        if (isFiring && gunAudioSource != null)
        {
            isFiring = false;
            gunAudioSource.Stop();
        }
    }

    void SwitchWeapon(int weaponIndex)
    {
        if (weaponIndex != currentWeaponIndex && weaponIndex < weapons.Length)
        {
            // Stop any playing sounds when switching weapons
            StopFiring();

            DeactivateWeapon(currentWeaponIndex);
            ActivateWeapon(weaponIndex);
            currentWeaponIndex = weaponIndex;
        }
    }

    void ActivateWeapon(int index)
    {
        weapons[index].SetActive(true);
        weaponImages[index].SetActive(true); // Activate corresponding image
        Animator anim = weapons[index].GetComponent<Animator>();
        if (anim != null)
        {
            anim.SetBool("isActive", true);
            anim.SetTrigger("draw");
        }
    }

    void DeactivateWeapon(int index)
    {
        Animator anim = weapons[index].GetComponent<Animator>();
        if (anim != null)
        {
            anim.SetBool("isActive", false);
        }
        weapons[index].SetActive(false);
        weaponImages[index].SetActive(false);
    }

    void PlayReloadSound()
    {
        if (gunAudioSource != null && currentWeaponIndex < reloadSounds.Length && reloadSounds[currentWeaponIndex] != null)
        {
            // Stop firing sound if it's playing
            if (isFiring)
            {
                StopFiring();
            }

            // Play reload sound as a one-shot to not interrupt the current sound
            gunAudioSource.PlayOneShot(reloadSounds[currentWeaponIndex], baseSoundVolume);
        }
    }
    private void InitializeAudioSource()
    {
        if (gunAudioSource != null)
        {
            gunAudioSource.loop = true;
            gunAudioSource.playOnAwake = false; // Prevent auto-play
            gunAudioSource.volume = baseSoundVolume;
            gunAudioSource.Stop(); // Ensure it's not playing at start
        }
    }
}
