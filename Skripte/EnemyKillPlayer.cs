using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyKillPlayer : MonoBehaviour
{
    [Tooltip("Reference to the manager on the activation trigger")]
    public EnemyPathTrigger manager;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && manager != null)
        {
            
            manager.HandlePlayerHit(other);
        }
    }
}
