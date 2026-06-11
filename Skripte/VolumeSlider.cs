using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video; 

public class VolumeSlider : MonoBehaviour
{
    [Header("UI")]
    public Slider slider;

    [Header("Settings")]
    public bool rememberChoice = true;
    public const string PREF_KEY = "MASTER_VOLUME";

    [Header("Optional: Video Players to control")]
    public VideoPlayer[] videoPlayers; 

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void ApplySavedVolumeAtSceneLoad()
    {
        float v = PlayerPrefs.GetFloat(PREF_KEY, 1f);
        AudioListener.volume = Mathf.Clamp01(v);
    }

    private void OnEnable()
    {
        float startVolume = rememberChoice ? PlayerPrefs.GetFloat(PREF_KEY, 1f) : 1f;
        startVolume = Mathf.Clamp01(startVolume);

        slider.SetValueWithoutNotify(startVolume);
        ApplyVolume(startVolume);

        slider.onValueChanged.AddListener(OnSliderChanged);
    }

    private void OnDisable()
    {
        slider.onValueChanged.RemoveListener(OnSliderChanged);
    }

    private void OnSliderChanged(float value)
    {
        ApplyVolume(value);
        if (rememberChoice)
            PlayerPrefs.SetFloat(PREF_KEY, value);
    }

    private void ApplyVolume(float value)
    {
        AudioListener.volume = value;

        
        foreach (var vp in videoPlayers)
        {
            if (vp != null && vp.audioOutputMode == VideoAudioOutputMode.Direct)
            {
                for (ushort i = 0; i < vp.audioTrackCount; i++)
                    vp.SetDirectAudioVolume(i, value);
            }
        }
    }
}
