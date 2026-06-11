using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Light))]
public class LightRangePulse : MonoBehaviour
{
    [Header("Range vrijednosti")]
    public float minRange = 5f;   
    public float maxRange = 10f;  

    [Header("Postavke brzine")]
    public float speed = 2f;      

    private Light pointLight;

    void Start()
    {
        pointLight = GetComponent<Light>();

        if (pointLight.type != LightType.Point)
            Debug.LogWarning("⚠ Ova skripta je zamišljena za Point Light, ali može raditi i na drugim tipovima svjetla.");
    }

    void Update()
    {
        
        float t = (Mathf.Sin(Time.time * speed) + 1f) / 2f;
        pointLight.range = Mathf.Lerp(minRange, maxRange, t);
    }
}