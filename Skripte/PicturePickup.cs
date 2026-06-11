using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PicturePickup : MonoBehaviour
{
    [Header("UI Prompt")]
    [SerializeField] private GameObject pressCanvas;

    [Header("Sound Effect")]
    [SerializeField] private AudioClip pickupSound;
    private AudioSource audioSource;

    public static bool hasPicture = false;

    private bool playerInRange = false;

    void Start()
    {
        if (pressCanvas != null)
            pressCanvas.SetActive(false);

        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();
    }

    void Update()
    {
        if (playerInRange && Input.GetKeyDown(KeyCode.E))
        {
            hasPicture = true;

            if (pickupSound != null)
                audioSource.PlayOneShot(pickupSound);

            if (pressCanvas != null)
                pressCanvas.SetActive(false);

            GetComponent<MeshRenderer>().enabled = false;
            GetComponent<Collider>().enabled = false;

            Destroy(gameObject, pickupSound != null ? pickupSound.length : 0.1f);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !hasPicture)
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
}
