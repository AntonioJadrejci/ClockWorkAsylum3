using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DoorController : MonoBehaviour
{
    [Header("Door Setup")]
    public float openAngle = 90f; 
    public float openSpeed = 2f;
    public bool isLocked = true; 

    [Header("Audio Clips")]
    public AudioClip openCloseSound; 
    public AudioClip lockedSound; 

    private Quaternion closedRotation;
    private Quaternion openRotation;
    private bool isOpen = false;
    private bool playerNearby = false;
    private AudioSource audioSource;

    void Start()
    {
        closedRotation = transform.rotation;
        openRotation = Quaternion.Euler(transform.eulerAngles + new Vector3(0, openAngle, 0));

        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();
    }

    void Update()
    {
        if (playerNearby && Input.GetKeyDown(KeyCode.E))
        {
            if (isLocked)
            {
                PlaySound(lockedSound);
            }
            else
            {
                isOpen = !isOpen;
                PlaySound(openCloseSound);
            }
        }

        
        Quaternion targetRotation = isOpen ? openRotation : closedRotation;
        transform.rotation = Quaternion.Lerp(transform.rotation, targetRotation, Time.deltaTime * openSpeed);
    }

    private void PlaySound(AudioClip clip)
    {
        if (clip != null && audioSource != null)
        {
            audioSource.PlayOneShot(clip);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = false;
        }
    }

    
    public void UnlockDoor()
    {
        isLocked = false;
    }
}
