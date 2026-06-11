using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlaySoundOnTrigger : MonoBehaviour
{
    [Header("Postavi zvuk u Inspectoru")]
    public AudioClip soundEffect;

    [Header("Audio izvor (ako želiš odvojiti od Playera)")]
    public AudioSource audioSource;

    [Header("Tag playera")]
    public string playerTag = "Player";

    private bool hasPlayed = false; 

    private void Start()
    {
        // Ako nema postavljenog audio izvora, automatski ga dodaj
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        // Loop uključen
        audioSource.loop = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        // Samo prvi put pokreće zvuk
        if (!hasPlayed && other.CompareTag(playerTag) && soundEffect != null)
        {
            audioSource.clip = soundEffect;
            audioSource.Play();
            hasPlayed = true; 
        }
    }
}
