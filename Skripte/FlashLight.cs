using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ToggleSpotlight : MonoBehaviour
{
    [Header("Light & Audio Setup")]
    public Light spotlight; 
    public AudioClip toggleSound; 

    private AudioSource audioSource;
    private bool isLightOn = false; 

    void Start()
    {
        
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        audioSource.playOnAwake = false;

        
        if (spotlight != null)
        {
            spotlight.enabled = false;
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.T))
        {
            isLightOn = !isLightOn;

            if (spotlight != null)
            {
                spotlight.enabled = isLightOn;
            }

            if (toggleSound != null && audioSource != null)
            {
                audioSource.PlayOneShot(toggleSound);
            }
        }
    }
}
