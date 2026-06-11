using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class CatSatManager : MonoBehaviour
{
    public static CatSatManager Instance;

    [Header("UI References")]
    public TextMeshProUGUI catSatCounterText;

    [Header("Settings")]
    public int totalCatSats = 5;

    private int collectedCatSats = 0;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        UpdateUI();
    }

    public void AddCatSat()
    {
        collectedCatSats++;
        if (collectedCatSats > totalCatSats)
            collectedCatSats = totalCatSats;

        UpdateUI();
    }

    private void UpdateUI()
    {
        
        catSatCounterText.text = collectedCatSats + "/" + totalCatSats + " cats";

        
        if (collectedCatSats == totalCatSats)
        {
            catSatCounterText.color = Color.green;
        }
        else
        {
            catSatCounterText.color = Color.white; 
        }
    }
}
