using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CatSat : MonoBehaviour
{
    [Header("UI & Audio")]
    public GameObject catSatUI;
    public AudioClip pickupSound;

    private bool isPlayerNearby = false;
    private bool isCollected = false;

    void Start()
    {
        if (catSatUI != null)
            catSatUI.SetActive(false);
    }

    void Update()
    {
        if (isPlayerNearby && !isCollected && Input.GetKeyDown(KeyCode.E))
        {
            CollectCatSat();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerNearby = true;
            if (catSatUI != null)
                catSatUI.SetActive(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerNearby = false;
            if (catSatUI != null)
                catSatUI.SetActive(false);
        }
    }

    private void CollectCatSat()
    {
        isCollected = true;

        if (catSatUI != null)
            catSatUI.SetActive(false);

        
        if (pickupSound != null)
        {
            AudioSource.PlayClipAtPoint(pickupSound, transform.position);
        }

        
        Destroy(gameObject);

        
        CatSatManager.Instance.AddCatSat();
    }
}
