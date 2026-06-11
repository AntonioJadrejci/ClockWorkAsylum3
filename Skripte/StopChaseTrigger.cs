using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StopChaseTrigger : MonoBehaviour
{
    [Tooltip("Referenca na EnemyPathTrigger koji kontrolira ovog neprijatelja")]
    public EnemyPathTrigger enemyPathTrigger;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && enemyPathTrigger != null)
        {
            Debug.Log("🛑 Player triggered stop chase");

            
            enemyPathTrigger.StopChaseSound();

            
            enemyPathTrigger.StartCoroutine(enemyPathTrigger.ResetEncounter());
        }
    }
}
