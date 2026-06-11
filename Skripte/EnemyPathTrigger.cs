using System.Collections;
using System.Collections.Generic;

using UnityEngine;

public class EnemyPathTrigger : MonoBehaviour
{
    [Header("Enemy Settings")]
    public GameObject enemy;            
    public Transform spawnPoint;        
    public Transform target;            

    [Header("Opposite Object")]
    [Tooltip("Ovaj objekt se ponaša suprotno od enemy-ja: sakrije se kad enemy spawna, pojavi se kad chase završi.")]
    public GameObject oppositeObject;

    [Header("Sound Effects")]
    public AudioClip spawnSound;        
    public AudioClip chaseSound;        

    [Header("Respawn Settings")]
    public RespawnTrigger respawnTrigger; 

    private AudioSource oneShotAudio;       
    private AudioSource chaseAudioSource;   
    private bool hasSpawned = false;

    private void Awake()
    {
        oneShotAudio = GetComponent<AudioSource>();
        if (oneShotAudio == null) oneShotAudio = gameObject.AddComponent<AudioSource>();

        chaseAudioSource = gameObject.AddComponent<AudioSource>();
        chaseAudioSource.loop = true;
        chaseAudioSource.playOnAwake = false;
    }

    private void Start()
    {
        
        if (enemy != null) enemy.SetActive(false);

        
        if (target == null)
        {
            var p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) target = p.transform;
        }

        
        SetOppositeObjectActive(true);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (hasSpawned) return;
        if (!other.CompareTag("Player")) return;

        SpawnEnemy();
        hasSpawned = true;
    }

    private void SpawnEnemy()
    {
        if (enemy == null || spawnPoint == null) return;

        
        enemy.transform.position = spawnPoint.position;
        enemy.transform.rotation = spawnPoint.rotation;
        enemy.SetActive(true);

        
        SetOppositeObjectActive(false);

        
        var ai = enemy.GetComponent<SimpleChaseAI>();
        if (ai == null) ai = enemy.AddComponent<SimpleChaseAI>();
        ai.target = target;

        
        if (spawnSound != null) oneShotAudio.PlayOneShot(spawnSound);

        
        if (chaseSound != null)
        {
            chaseAudioSource.clip = chaseSound;
            if (!chaseAudioSource.isPlaying) chaseAudioSource.Play();
        }
    }

    
    public void HandlePlayerHit(Collider player)
    {
        
        StopChaseSound();

        
        if (respawnTrigger != null && player != null)
            StartCoroutine(respawnTrigger.RespawnPlayerCoroutine(player));

        
        StartCoroutine(ResetEncounter());
    }

   
    public IEnumerator ResetEncounter()
    {
        
        yield return new WaitForSeconds(0.2f);

        hasSpawned = false;

        
        if (enemy != null)
        {
            
            var ai = enemy.GetComponent<SimpleChaseAI>();
            if (ai != null) ai.enabled = false;

            enemy.SetActive(false);

            if (spawnPoint != null)
            {
                enemy.transform.position = spawnPoint.position;
                enemy.transform.rotation = spawnPoint.rotation;
            }

            if (ai != null) ai.enabled = true;
        }

        
        StopChaseSound();

        
        SetOppositeObjectActive(true);
    }

    public void StopChaseSound()
    {
        if (chaseAudioSource != null && chaseAudioSource.isPlaying)
            chaseAudioSource.Stop();
    }

    private void SetOppositeObjectActive(bool active)
    {
        if (oppositeObject != null && oppositeObject.activeSelf != active)
            oppositeObject.SetActive(active);
    }
}
