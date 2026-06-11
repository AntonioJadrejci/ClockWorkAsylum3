using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DisableTriggerAndDeactivateObjects : MonoBehaviour
{
    [Header("Ciljani objekt kojem isključujemo isTrigger")]
    [SerializeField] private GameObject targetObject;

    [Header("Objekti koje želimo deaktivirati")]
    [SerializeField] private GameObject[] objectsToDeactivate = new GameObject[6];

    [Header("Zvuk koji se pusti kad se izvrši akcija")]
    [SerializeField] private AudioClip triggerSound;   // bilo koji MP3/WAV
    [SerializeField] private float triggerSoundVolume = 1f;

    private bool alreadyTriggered = false;

    private void OnTriggerEnter(Collider other)
    {
        if (alreadyTriggered) return;

        if (other.CompareTag("Player"))
        {
            alreadyTriggered = true;

            // 1. Isključi isTrigger na ciljanom objektu
            if (targetObject != null)
            {
                Collider targetCollider = targetObject.GetComponent<Collider>();
                if (targetCollider != null)
                {
                    targetCollider.isTrigger = false;
                    Debug.Log("isTrigger isključen na objektu: " + targetObject.name);
                }
            }

            // 2. Deaktiviraj dodatne objekte
            foreach (GameObject obj in objectsToDeactivate)
            {
                if (obj != null)
                {
                    obj.SetActive(false);
                    Debug.Log("Deaktiviran objekt: " + obj.name);
                }
            }

            // 3. Pusti zvuk ako je postavljen
            if (triggerSound != null)
            {
                AudioSource.PlayClipAtPoint(triggerSound, transform.position, triggerSoundVolume);
                Debug.Log("🎵 Trigger sound pušten!");
            }
        }
    }
}
