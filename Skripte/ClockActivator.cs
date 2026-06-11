using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ClockActivator : MonoBehaviour
{
    public ClockPuzzle clockPuzzle;
    private bool playerInZone = false;

    void Update()
    {
        // Ako igrač stoji u zoni i pritisne E, samo AKTIVIRA taj sat
        if (playerInZone && Input.GetKeyDown(KeyCode.E))
        {
            ClockPuzzleManager.Instance.SetActiveClock(clockPuzzle);
            Debug.Log($"Player activated {clockPuzzle.name}");
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
            playerInZone = true;
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
            playerInZone = false;
    }
}

