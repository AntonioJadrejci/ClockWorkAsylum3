using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ClockPuzzleReset : MonoBehaviour
{
    [Header("Clock Puzzle Manager")]
    public ClockRemovalPuzzle clockPuzzle;

    [Header("UI prompt (optional)")]
    public GameObject resetPromptCanvas;

    [Header("Zvuk kada pritisneš E")]
    public AudioClip resetSound;
    public AudioSource audioSource;

    private bool playerInRange = false;

    void Start()
    {
        if (resetPromptCanvas != null)
            resetPromptCanvas.SetActive(false);

        
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
    }

    void Update()
    {
        if (playerInRange && Input.GetKeyDown(KeyCode.E))
        {
            
            clockPuzzle.ResetPuzzleFromButton();

            
            if (resetSound != null)
            {
                audioSource.PlayOneShot(resetSound);
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
            if (resetPromptCanvas != null)
                resetPromptCanvas.SetActive(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
            if (resetPromptCanvas != null)
                resetPromptCanvas.SetActive(false);
        }
    }
}
