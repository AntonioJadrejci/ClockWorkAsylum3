using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Video;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;

[RequireComponent(typeof(VideoPlayer))]
public class IntroVideoLoader2 : MonoBehaviour
{
    [Header("Next Scene")]
    [SerializeField] private string nextSceneName = "Sophie 3rd Person Character";

    [Header("Loading Screen")]
    public GameObject loadingScreen; 
    public Image loadingImage;       
    public Text loadingText;         

    private VideoPlayer vp;
    private bool isLoading = false;

    private void Awake()
    {
        vp = GetComponent<VideoPlayer>();

        vp.isLooping = false;
        vp.playOnAwake = true;

        vp.loopPointReached += OnVideoFinished;

        if (loadingScreen != null)
            loadingScreen.SetActive(false); 
    }

    private void Start()
    {
        vp.Play();
    }

    private void Update()
    {
        if (isLoading) return;

        
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Escape))
        {
            StartCoroutine(LoadNextSceneAsync());
        }
    }

    private void OnVideoFinished(VideoPlayer source)
    {
        if (!isLoading)
            StartCoroutine(LoadNextSceneAsync());
    }

    private IEnumerator LoadNextSceneAsync()
    {
        isLoading = true;

        if (loadingScreen != null)
            loadingScreen.SetActive(true);

        if (loadingText != null)
            loadingText.text = "Loading...";

        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(nextSceneName);
        asyncLoad.allowSceneActivation = false;

        while (!asyncLoad.isDone)
        {
            
            float progress = Mathf.Clamp01(asyncLoad.progress / 0.9f);

            if (loadingText != null)
                loadingText.text = "Loading... " + (progress * 100f).ToString("F0") + "%";

            if (progress >= 1f)
            {
                
                asyncLoad.allowSceneActivation = true;
            }

            yield return null;
        }
    }
}
