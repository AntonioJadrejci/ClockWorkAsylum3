using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIInteractPrompt : MonoBehaviour
{
    [Header("UI Prompt")]
    [SerializeField] private GameObject pressCanvas; // Canvas za "Press E"

    private void Start()
    {
        // Sakrij prompt na početku
        if (pressCanvas != null)
            pressCanvas.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (pressCanvas != null)
                pressCanvas.SetActive(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (pressCanvas != null)
                pressCanvas.SetActive(false);
        }
    }
}
