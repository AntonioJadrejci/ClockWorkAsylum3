using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FlashlightController : MonoBehaviour
{
    [Header("Rotation Settings")]
    public float rotationSpeed = 50f;
    public float returnSpeed = 5f;

    private Quaternion defaultRotation;
    private Quaternion targetRotation;
    private bool isRotating = false;

    void Start()
    {
        defaultRotation = transform.rotation;
        targetRotation = defaultRotation;
    }

    void Update()
    {
        isRotating = false;
        Vector3 inputRotation = Vector3.zero;

        
        if (Input.GetKey(KeyCode.LeftArrow))
        {
            inputRotation.y -= 1;
            isRotating = true;
        }
        if (Input.GetKey(KeyCode.RightArrow))
        {
            inputRotation.y += 1;
            isRotating = true;
        }
        if (Input.GetKey(KeyCode.UpArrow))
        {
            inputRotation.x -= 1; 
            isRotating = true;
        }
        if (Input.GetKey(KeyCode.DownArrow))
        {
            inputRotation.x += 1;
            isRotating = true;
        }

        if (isRotating)
        {
            
            targetRotation = Quaternion.Euler(transform.eulerAngles + inputRotation * rotationSpeed * Time.deltaTime);
        }
        else
        {
            
            targetRotation = Quaternion.Lerp(targetRotation, defaultRotation, Time.deltaTime * returnSpeed);
        }

        transform.rotation = targetRotation;
    }
}
