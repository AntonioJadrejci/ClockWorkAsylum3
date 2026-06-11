using System.Collections;
using System.Collections.Generic;

using UnityEngine;

[RequireComponent(typeof(Collider))]
public class RespawnTrigger : MonoBehaviour
{
    [Header("Respawn")]
    public Transform respawnPoint;
    public float respawnDelay = 0.1f;

    [Header("Detection")]
    public bool requireTag = true;
    public string playerTag = "Player";
    public bool onlyOnce = false;

    private bool used = false;

    private void Reset()
    {
       
        var col = GetComponent<Collider>();
        if (col) col.isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (onlyOnce && used) return;
        if (requireTag && !other.CompareTag(playerTag)) return;

        if (respawnPoint == null)
        {
            Debug.LogWarning("[RespawnTrigger] No respawnPoint assigned.");
            return;
        }

        used = true;
        Debug.Log($"[RespawnTrigger] Respawning {other.name}...");
        StartCoroutine(RespawnPlayerCoroutine(other));
    }

    public IEnumerator RespawnPlayerCoroutine(Collider player)
    {
        yield return new WaitForSeconds(respawnDelay);

        
        CharacterController cc = player.GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false;

        
        Rigidbody rb = player.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.velocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

       
        player.transform.SetPositionAndRotation(respawnPoint.position, respawnPoint.rotation);

      
        if (cc != null) cc.enabled = true;
    }
}
