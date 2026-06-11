using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActivateAfterPicture : MonoBehaviour
{
    [Header("Glavni objekti za aktivaciju")]
    [SerializeField] private GameObject objectToActivate;
    [SerializeField] private GameObject object2;
    [SerializeField] private GameObject object3;
    [SerializeField] private GameObject object4;
    [SerializeField] private GameObject object5;
    [SerializeField] private GameObject object6;

    [Header("Objekt kojem se uključuje Trigger (prolaz kroz objekt)")]
    [SerializeField] private GameObject objectWithCollider;

    [Header("UI")]
    [SerializeField] private GameObject pressCanvas;

    [Header("Sound Effects")]
    [SerializeField] private AudioClip buttonClickSound;    
    [SerializeField] private AudioClip unlockSound;         

    private AudioSource audioSource;
    private bool playerInRange = false;
    private bool activated = false;

    void Start()
    {
        
        if (pressCanvas != null)
            pressCanvas.SetActive(false);

        
        GameObject[] allObjects = { objectToActivate, object2, object3, object4, object5, object6 };
        foreach (GameObject obj in allObjects)
        {
            if (obj != null)
                obj.SetActive(false);
        }

        
        if (objectWithCollider != null)
        {
            Collider col = objectWithCollider.GetComponent<Collider>();
            if (col != null)
            {
                col.enabled = true;      
                col.isTrigger = false;  
            }
        }

        
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();
    }

    void Update()
    {
        if (playerInRange && !activated && Input.GetKeyDown(KeyCode.E))
        {
            
            if (buttonClickSound != null)
                audioSource.PlayOneShot(buttonClickSound);

            
            if (PlacePicture.picturePlaced)
            {
                
                GameObject[] allObjects = { objectToActivate, object2, object3, object4, object5, object6 };
                foreach (GameObject obj in allObjects)
                {
                    if (obj != null)
                        obj.SetActive(true);
                }

                
                if (objectWithCollider != null)
                {
                    Collider col = objectWithCollider.GetComponent<Collider>();
                    if (col != null)
                    {
                        col.enabled = true;      
                        col.isTrigger = true;    
                    }
                }

                
                if (unlockSound != null)
                    audioSource.PlayOneShot(unlockSound);

                activated = true;

                if (pressCanvas != null)
                    pressCanvas.SetActive(false);
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;

            if (pressCanvas != null && !activated)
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

