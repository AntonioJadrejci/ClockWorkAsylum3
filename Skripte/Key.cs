using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Key : MonoBehaviour
{
    [Header("Door to Unlock")]
    public DoorController doorToUnlock;

    [Header("Sound")]
    public AudioClip pickupSound;

    [Header("UI Prompt")]
    [SerializeField] private GameObject pressCanvas; 

    private AudioSource audioSource;
    private bool playerInRange = false;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        if (pressCanvas != null)
            pressCanvas.SetActive(false); 
    }

    void Update()
    {
        if (playerInRange && Input.GetKeyDown(KeyCode.E))
        {
            PickupKey();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;

            if (pressCanvas != null)
                pressCanvas.SetActive(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;

            if (pressCanvas != null)
                pressCanvas.SetActive(false);
        }
    }

    private void PickupKey()
    {
        if (doorToUnlock != null)
        {
            doorToUnlock.UnlockDoor();
        }

        if (pressCanvas != null)
            pressCanvas.SetActive(false);

        
        if (pickupSound != null && audioSource != null)
            audioSource.PlayOneShot(pickupSound);

        
        GetComponent<MeshRenderer>().enabled = false;
        GetComponent<Collider>().enabled = false;

        
        StartCoroutine(DisableAfterSound());
    }

    private System.Collections.IEnumerator DisableAfterSound()
    {
        float delay = pickupSound != null ? pickupSound.length : 0.1f;
        yield return new WaitForSeconds(delay);
        Destroy(gameObject); 
    }
}
