using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlacePicture : MonoBehaviour
{
    public static bool picturePlaced = false; 

    [SerializeField] private GameObject pictureToActivate;
    [SerializeField] private GameObject pressCanvas;

    [Header("Sound Effect")]
    [SerializeField] private AudioClip placeSound;
    private AudioSource audioSource;

    private bool playerInRange = false;

    void Start()
    {
        if (pressCanvas != null)
            pressCanvas.SetActive(false);

        if (pictureToActivate != null)
            pictureToActivate.SetActive(false);

        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();
    }

    void Update()
    {
        if (playerInRange && !picturePlaced && PicturePickup.hasPicture && Input.GetKeyDown(KeyCode.E))
        {
            if (pictureToActivate != null)
                pictureToActivate.SetActive(true);

            if (placeSound != null)
                audioSource.PlayOneShot(placeSound);

            picturePlaced = true;

            if (pressCanvas != null)
                pressCanvas.SetActive(false);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && PicturePickup.hasPicture && !picturePlaced)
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
