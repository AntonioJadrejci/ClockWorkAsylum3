using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;


[RequireComponent(typeof(Collider))]
public class LoadSceneOnTrigger : MonoBehaviour
{
    [Header("Scene")]
    [Tooltip("Točan naziv scene iz Build Settings")]
    public string sceneName;

    [Header("Options")]
    [Tooltip("Učitaj scenu samo ako je ušao objekt s ovim tagom (npr. Player)")]
    public bool requireTag = true;
    public string requiredTag = "Player";
    [Tooltip("Odgoda prije učitavanja scene (sec)")]
    public float loadDelay = 0f;
    [Tooltip("Spriječi višestruke triggere")]
    public bool onlyOnce = true;

    private bool triggered = false;

    private void Reset()
    {
        
        var col = GetComponent<Collider>();
        if (col) col.isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (onlyOnce && triggered) return;
        if (requireTag && !other.CompareTag(requiredTag)) return;
        if (string.IsNullOrEmpty(sceneName))
        {
            Debug.LogWarning("[LoadSceneOnTrigger] sceneName nije postavljen!");
            return;
        }

        triggered = true;
        StartCoroutine(LoadSceneRoutine());
    }

    private IEnumerator LoadSceneRoutine()
    {
        if (loadDelay > 0f)
            yield return new WaitForSeconds(loadDelay);

        SceneManager.LoadScene(sceneName);
    }
}
