using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Video;
using UnityEngine.SceneManagement;

public class IntroVideoLoader : MonoBehaviour
{
    [SerializeField] private string nextSceneName = "MainMenu";
    private VideoPlayer vp;

    void Awake()
    {
        vp = GetComponent<VideoPlayer>();
        if (vp == null)
        {
            vp = gameObject.AddComponent<VideoPlayer>();
        }

        // Ako nisi ručno zadao VideoClip u Inspectoru, može i URL:
        // vp.url = "Assets/Video/intro.mp4";  // ili Application.streamingAssetsPath + "/intro.mp4";

        vp.isLooping = false;
        vp.playOnAwake = true;

        // Kad dođe do kraja klipa:
        vp.loopPointReached += OnVideoFinished;
    }

    void Start()
    {
        // Krene odmah kad se scena pokrene
        vp.Play();
    }

    private void OnVideoFinished(VideoPlayer source)
    {
        SceneManager.LoadScene(nextSceneName);
    }

    // (Opcionalno) dopusti skip tipkom
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.Space))
        {
            SceneManager.LoadScene(nextSceneName);
        }
    }
}
