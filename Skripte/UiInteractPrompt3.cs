using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UiInteractPrompt3 : MonoBehaviour
{
    [Header("UI Prompt")]
    [SerializeField] private GameObject pressCanvas; 

    [Header("Hide If Active")]
    [SerializeField] private GameObject blockerObject;
    

    private bool playerInside = false;

    private void Start()
    {
        if (pressCanvas != null)
            pressCanvas.SetActive(false);
    }

    private void Update()
    {
        
        if (playerInside && !CanShowPrompt())
        {
            if (pressCanvas != null && pressCanvas.activeSelf)
                pressCanvas.SetActive(false);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInside = true;

            if (pressCanvas != null && CanShowPrompt())
                pressCanvas.SetActive(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInside = false;

            if (pressCanvas != null)
                pressCanvas.SetActive(false);
        }
    }

    private bool CanShowPrompt()
    {
        
        if (blockerObject == null)
            return true;

        
        if (blockerObject.activeInHierarchy)
            return false;

        
        return true;
    }
}
