using System.Collections;
using System.Collections.Generic;

using UnityEngine;

public class ClockPuzzle : MonoBehaviour
{
    [Header("Clock Hands")]
    public Transform hourHandPivot;
    public Transform minuteHandPivot;

    [Header("Target Time")]
    public float targetHour = 9f;      
    public float targetMinute = 45f;

    [Header("Unlock Object")]
    public GameObject objectToUnlock;

    [Header("Lights")]
    public GameObject redLight;    
    public GameObject greenLight;  

    [Header("Audio")]
    public AudioClip successSound;     
    public float successVolume = 1f;

    public AudioClip handMoveSound;    
    public float moveVolume = 1f;

    private float currentHour = 12f;
    private float currentMinute = 0f;

    private bool isSolved = false;
    [HideInInspector] public bool isActive = false;

    private AudioSource audioSource;

    void Start()
    {
        audioSource = gameObject.AddComponent<AudioSource>();

        
        ChangeHour(0, false);
        ChangeMinute(0, false);

        
        if (redLight != null) redLight.SetActive(true);
        if (greenLight != null) greenLight.SetActive(false);
    }

    void Update()
    {
        if (!isActive || isSolved) return;

        
        if (Input.GetKeyDown(KeyCode.R))
            ChangeHour(1f);
        if (Input.GetKeyDown(KeyCode.F))
            ChangeHour(-1f);

       
        if (Input.GetKeyDown(KeyCode.E))
            ChangeMinute(5f);
        if (Input.GetKeyDown(KeyCode.Q))
            ChangeMinute(-5f);

        
        if (Input.GetKeyDown(KeyCode.Return))
            CheckTime();
    }

    public void ChangeHour(float delta, bool playSound = true)
    {
        currentHour = (currentHour + delta) % 12f;
        if (currentHour < 0) currentHour += 12f;

        hourHandPivot.localRotation = Quaternion.Euler(0f, 0f, -30f * currentHour);

        if (playSound) PlayMoveSound();
    }

    public void ChangeMinute(float delta, bool playSound = true)
    {
        currentMinute = (currentMinute + delta) % 60f;
        if (currentMinute < 0) currentMinute += 60f;

        minuteHandPivot.localRotation = Quaternion.Euler(0f, 0f, -6f * currentMinute);

        if (playSound) PlayMoveSound();
    }

    void CheckTime()
    {
        Debug.Log($"[DEBUG] Checking {name} -> Current: {currentHour}:{currentMinute} vs Target: {targetHour}:{targetMinute}");

        bool hourMatch = Mathf.RoundToInt(currentHour) == Mathf.RoundToInt(targetHour);
        bool minuteMatch = Mathf.RoundToInt(currentMinute) == Mathf.RoundToInt(targetMinute);

        if (hourMatch && minuteMatch)
        {
            Debug.Log($" Correct time for {name}!");
            isSolved = true;

            if (successSound != null)
                audioSource.PlayOneShot(successSound, successVolume);

            if (objectToUnlock != null)
                objectToUnlock.SetActive(true);

            if (redLight != null) redLight.SetActive(false);
            if (greenLight != null) greenLight.SetActive(true);

            ClockPuzzleManager.Instance.NotifySolved(this);
        }
        else
        {
            Debug.Log($" Wrong time on {name}! Try again.");
        }
    }

    void PlayMoveSound()
    {
        if (handMoveSound != null)
            audioSource.PlayOneShot(handMoveSound, moveVolume);
    }
}
