using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LeverTriggerHelper : MonoBehaviour
{
    public TimeMachineLevers leverManager;
    public int leverIndex; 

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            leverManager.SetActiveLever(leverIndex, true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            leverManager.SetActiveLever(leverIndex, false);
        }
    }
}
