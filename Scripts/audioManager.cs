using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class audioManager : MonoBehaviour
{
    [Header("Audio Sources")]
    public AudioSource breathingSound;
    public AudioSource walkSound;
    public AudioSource runSound;

    private void Start()
    {
        PlayBreathingSound();
    }

    private void PlayBreathingSound()
    {
        if (breathingSound != null)
        {
            breathingSound.loop = true; // Ensure the sound loops
            breathingSound.Play(); // Start playing the sound
        }
    }

    public void PlayWalkSound()
    {
        if (walkSound != null && !walkSound.isPlaying)
        {
            walkSound.loop = true;
            walkSound.Play();
        }
    }

    public void StopWalkSound()
    {
        if (walkSound != null && walkSound.isPlaying)
        {
            walkSound.Stop();
        }
    }

    public void PlayRunSound()
    {
        if (runSound != null && !runSound.isPlaying)
        {
            runSound.loop = true;
            runSound.Play();
        }
    }

    public void StopRunSound()
    {
        if (runSound != null && runSound.isPlaying)
        {
            runSound.Stop();
        }
    }
}
