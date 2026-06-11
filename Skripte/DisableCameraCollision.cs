using UnityEngine;
using Cinemachine;

public class DisableCinemachineCollision : MonoBehaviour
{
    private void Awake()
    {
        
        var freeLookCameras = FindObjectsOfType<CinemachineFreeLook>();

        foreach (var cam in freeLookCameras)
        {
            
            var colliderExtension = cam.GetComponent<CinemachineCollider>();
            if (colliderExtension != null)
            {
                
                colliderExtension.enabled = false;
                Debug.Log("CinemachineCollider on " + cam.name + " disabled.");
            }
        }
    }
}
