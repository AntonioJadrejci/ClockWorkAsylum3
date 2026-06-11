using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class PlayAudio : MonoBehaviour
{
    [Header("Audio Settings")]
    [Tooltip("Zvuk koji želiš pustiti (MP3/WAV)")]
    public AudioClip clip;

    [Tooltip("Glasnoća zvuka (0-1)")]
    [Range(0f, 1f)]
    public float volume = 1f;

    [Tooltip("Automatski pusti zvuk na startu scene")]
    public bool playOnStart = false;

    private AudioSource audioSource;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false; 
    }

    void Start()
    {
        if (playOnStart && clip != null)
            PlaySound();
    }

    
    public void PlaySound()
    {
        if (clip != null)
            audioSource.PlayOneShot(clip, volume);
        else
            Debug.LogWarning("[PlayAudio] Nema AudioClip postavljen!");
    }

    
    public void PlayLoop()
    {
        if (clip != null)
        {
            audioSource.clip = clip;
            audioSource.volume = volume;
            audioSource.loop = true;
            audioSource.Play();
        }
        else
            Debug.LogWarning("[PlayAudio] Nema AudioClip postavljen!");
    }

   
    public void StopSound()
    {
        audioSource.Stop();
    }
}
