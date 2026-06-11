using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using System.Linq;

using TMPro; 

public class ResolutionDropdown : MonoBehaviour
{
    [Header("UI")]
    public TMP_Dropdown dropdown;

    [Header("Defaults")]
    public int defaultWidth = 2560;
    public int defaultHeight = 1440;
    public bool startFullscreen = true;

    [Header("Save/Load (optional)")]
    public bool rememberChoice = true;
    private const string PREF_KEY = "RESOLUTION_INDEX";

    
    private List<Resolution> uniqueResolutions = new List<Resolution>();
    private bool _initializing = true;

    void Start()
    {
        if (dropdown == null)
        {
            Debug.LogError("[ResolutionDropdown] Nije dodan TMP_Dropdown u inspectoru!");
            return;
        }

        
        var all = Screen.resolutions;

        
        uniqueResolutions = all
            .GroupBy(r => new { r.width, r.height })
            .Select(g => g.OrderByDescending(r => r.refreshRateRatio.value).First())
            .OrderBy(r => r.width * r.height) 
            .ToList();

       
        dropdown.ClearOptions();
        var options = uniqueResolutions
            .Select(r => new TMP_Dropdown.OptionData($"{r.width} x {r.height}"))
            .ToList();
        dropdown.AddOptions(options);

       
        int startIndex = FindIndex(defaultWidth, defaultHeight);
        if (rememberChoice && PlayerPrefs.HasKey(PREF_KEY))
        {
            int saved = PlayerPrefs.GetInt(PREF_KEY, startIndex);
            if (saved >= 0 && saved < uniqueResolutions.Count) startIndex = saved;
        }
        else if (startIndex < 0)
        {
            
            startIndex = uniqueResolutions.Count - 1;
        }

       
        ApplyResolution(startIndex, startFullscreen);
        _initializing = false;

        dropdown.value = startIndex;
        dropdown.RefreshShownValue();

        
        dropdown.onValueChanged.AddListener(OnDropdownChanged);
    }

    private void OnDestroy()
    {
        dropdown?.onValueChanged.RemoveListener(OnDropdownChanged);
    }

    private int FindIndex(int w, int h)
    {
        for (int i = 0; i < uniqueResolutions.Count; i++)
        {
            if (uniqueResolutions[i].width == w && uniqueResolutions[i].height == h)
                return i;
        }
        return -1;
    }

    private void OnDropdownChanged(int index)
    {
        if (_initializing) return;
        ApplyResolution(index, Screen.fullScreen); 

        if (rememberChoice)
            PlayerPrefs.SetInt(PREF_KEY, index);
    }

    private void ApplyResolution(int index, bool fullscreen)
    {
        if (index < 0 || index >= uniqueResolutions.Count) return;

        var r = uniqueResolutions[index];
        
        Screen.SetResolution(r.width, r.height, fullscreen);
        Debug.Log($"[ResolutionDropdown] Set: {r.width} x {r.height} @ {r.refreshRateRatio.value:0.##} Hz");
    }
}
