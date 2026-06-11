using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FlashlightRotation : MonoBehaviour
{
    [Header("Rotation Settings")]
    public float rotationAmount = 15f;
    public float rotationSpeed = 5f;
    public float returnSpeed = 3f;

    public Transform cameraTransform; 

    private Quaternion initialLocalRotation;
    private float currentXOffset = 0f;
    private float currentYOffset = 0f;

    void Start()
    {
        initialLocalRotation = transform.localRotation;

        if (cameraTransform == null && Camera.main != null)
        {
            cameraTransform = Camera.main.transform;
        }
    }

    void Update()
    {
        
        float targetXOffset = 0f;
        float targetYOffset = 0f;

        
        bool up = Input.GetKey(KeyCode.UpArrow);
        bool down = Input.GetKey(KeyCode.DownArrow);
        bool left = Input.GetKey(KeyCode.LeftArrow);
        bool right = Input.GetKey(KeyCode.RightArrow);

        if (up) targetXOffset = -rotationAmount;
        else if (down) targetXOffset = rotationAmount;

        if (left) targetYOffset = -rotationAmount;
        else if (right) targetYOffset = rotationAmount;

        
        float usedSpeedX = targetXOffset == 0 ? returnSpeed : rotationSpeed;
        float usedSpeedY = targetYOffset == 0 ? returnSpeed : rotationSpeed;

        currentXOffset = Mathf.Lerp(currentXOffset, targetXOffset, Time.deltaTime * usedSpeedX);
        currentYOffset = Mathf.Lerp(currentYOffset, targetYOffset, Time.deltaTime * usedSpeedY);

        
        if (cameraTransform != null)
        {
            Quaternion pitchRotation = Quaternion.AngleAxis(currentXOffset, cameraTransform.right);
            Quaternion yawRotation = Quaternion.AngleAxis(currentYOffset, cameraTransform.up);

            transform.rotation = (pitchRotation * yawRotation) * cameraTransform.rotation * initialLocalRotation;
        }
    }
}



