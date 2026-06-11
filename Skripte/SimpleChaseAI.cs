using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SimpleChaseAI : MonoBehaviour
{
    [Header("Target to follow (usually Player)")]
    public Transform target;

    [Header("Movement Settings")]
    public float moveSpeed = 4f;        
    public float turnSpeedDegPerSec = 720f; 
    public bool lockYToSelf = true;     

    void Update()
    {
        if (target == null) return;

        
        Vector3 targetPos = target.position;
        if (lockYToSelf) targetPos.y = transform.position.y;

        
        Vector3 toTarget = (targetPos - transform.position);
        if (toTarget.sqrMagnitude < 0.0001f) return; 

        
        Quaternion lookRot = Quaternion.LookRotation(toTarget.normalized, Vector3.up);
        transform.rotation = Quaternion.RotateTowards(
            transform.rotation,
            lookRot,
            turnSpeedDegPerSec * Time.deltaTime
        );

        
        transform.position = Vector3.MoveTowards(
            transform.position,
            targetPos,
            moveSpeed * Time.deltaTime
        );
    }
}
