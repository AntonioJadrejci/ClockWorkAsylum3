using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ClockRemovalPuzzle : MonoBehaviour
{
    [Header("Svi satovi (ukupno 15)")]
    public GameObject[] allClocks = new GameObject[15];

    [Header("Koja 3 sata trebaju ostati (točna)")]
    public GameObject[] correctClocks = new GameObject[3];

    [Header("Završni efekt nakon rješenja puzzle-a")]
    public AudioClip puzzleSolvedSound;
    public float solvedSoundVolume = 1f;
    public GameObject objectToShowAfterSolve;
    public GameObject objectWithColliderToTrigger;

    private HashSet<GameObject> currentlyRemovedClocks = new HashSet<GameObject>();
    private bool puzzleSolved = false;

    void Update()
    {
        if (puzzleSolved) return;

        if (Input.GetKeyDown(KeyCode.E))
        {
            CheckClockInteraction();
        }
    }

    void CheckClockInteraction()
    {
        foreach (GameObject clock in allClocks)
        {
            Collider clockCollider = clock.GetComponent<Collider>();
            if (clockCollider != null && clockCollider.bounds.Contains(PlayerPosition()))
            {
                ToggleClock(clock);
                CheckPuzzleState();
                break;
            }
        }
    }

    void ToggleClock(GameObject clock)
    {
        bool isActive = clock.activeSelf;
        clock.SetActive(!isActive);

        if (isActive)
            currentlyRemovedClocks.Add(clock);
        else
            currentlyRemovedClocks.Remove(clock);
    }

    void CheckPuzzleState()
    {
        if (currentlyRemovedClocks.Count != allClocks.Length - correctClocks.Length)
            return; 

        foreach (GameObject correctClock in correctClocks)
        {
            if (!correctClock.activeSelf)
            {
                Debug.Log("Wrong clock removed! Resetting...");
                ResetAllClocks();
                return;
            }
        }

        
        PuzzleSolved();
    }

    void ResetAllClocks()
    {
        foreach (GameObject clock in allClocks)
            clock.SetActive(true);

        currentlyRemovedClocks.Clear();
    }

    void PuzzleSolved()
    {
        puzzleSolved = true;
        Debug.Log("✅ Puzzle Solved!");

        if (puzzleSolvedSound != null)
            AudioSource.PlayClipAtPoint(puzzleSolvedSound, transform.position, solvedSoundVolume);

        if (objectToShowAfterSolve != null)
            objectToShowAfterSolve.SetActive(true);

        if (objectWithColliderToTrigger != null)
        {
            Collider col = objectWithColliderToTrigger.GetComponent<Collider>();
            if (col != null)
                col.isTrigger = true;
        }
    }

    Vector3 PlayerPosition()
    {
        return GameObject.FindGameObjectWithTag("Player").transform.position;
    }

    public void ResetPuzzleFromButton()
    {
        ResetAllClocks();
        puzzleSolved = false;
        Debug.Log("🔄 Puzzle reset by player.");
    }
}