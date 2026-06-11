using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TimeMachineLevers : MonoBehaviour
{
    [System.Serializable]
    public class LeverData
    {
        [Header("Lever Objects")]
        public Transform leverObject;

        [Header("Lever Lights (toggle objects)")]
        public GameObject redLightObject;
        public GameObject greenLightObject;

        [Header("On-Enter Show Object")]
        [Tooltip("Objekt koji se prikazuje dok je igrač u trigger zoni ove ručke (npr. UI 'Press E')")]
        public GameObject showWhileInTrigger;

        [Header("Lever Settings")]
        public float[] allowedAngles = { -45f, 0f, 45f };
        public int correctIndex = 0;

        [Header("Rotate SFX (per lever)")]
        public AudioClip rotateSound;
        [Range(0f, 1f)] public float rotateVolume = 1f;

        [HideInInspector] public int currentIndex = 0;
        [HideInInspector] public bool isCorrect = false;
    }

    [Header("Levers Setup")]
    public LeverData[] levers = new LeverData[3];

    [Header("TV Lights")]
    public GameObject tvRedLight;
    public GameObject tvGreenLight;

    [Header("Reward After Solving")]
    public GameObject objectToShow;
    public GameObject objectToHide;  
    public AudioClip successSound;
    public float soundVolume = 1f;

    private AudioSource audioSource;
    private LeverData activeLever = null;

    void Start()
    {
        audioSource = gameObject.AddComponent<AudioSource>();

        foreach (LeverData lever in levers)
        {
            if (lever.redLightObject != null) lever.redLightObject.SetActive(true);
            if (lever.greenLightObject != null) lever.greenLightObject.SetActive(false);
            if (lever.showWhileInTrigger != null) lever.showWhileInTrigger.SetActive(false);
        }

        if (tvRedLight != null) tvRedLight.SetActive(true);
        if (tvGreenLight != null) tvGreenLight.SetActive(false);

        if (objectToShow != null) objectToShow.SetActive(false);
    }

    void Update()
    {
        if (activeLever != null && Input.GetKeyDown(KeyCode.E))
        {
            RotateLever(activeLever);
        }
    }

    void RotateLever(LeverData lever)
    {
        lever.currentIndex++;
        if (lever.currentIndex >= lever.allowedAngles.Length)
            lever.currentIndex = 0;

        Vector3 rot = lever.leverObject.localEulerAngles;
        rot.x = lever.allowedAngles[lever.currentIndex];
        lever.leverObject.localEulerAngles = rot;

        if (lever.rotateSound != null)
            AudioSource.PlayClipAtPoint(lever.rotateSound, lever.leverObject.position, lever.rotateVolume);

        lever.isCorrect = (lever.currentIndex == lever.correctIndex);
        if (lever.redLightObject != null) lever.redLightObject.SetActive(!lever.isCorrect);
        if (lever.greenLightObject != null) lever.greenLightObject.SetActive(lever.isCorrect);

        CheckAllLevers();
    }

    void CheckAllLevers()
    {
        foreach (var lever in levers)
        {
            if (!lever.isCorrect)
            {
                if (tvRedLight != null) tvRedLight.SetActive(true);
                if (tvGreenLight != null) tvGreenLight.SetActive(false);
                return;
            }
        }

        
        if (tvRedLight != null) tvRedLight.SetActive(false);
        if (tvGreenLight != null) tvGreenLight.SetActive(true);

        if (objectToShow != null) objectToShow.SetActive(true);
        if (objectToHide != null) objectToHide.SetActive(false); 

        if (successSound != null) audioSource.PlayOneShot(successSound, soundVolume);
    }

    public void SetActiveLever(int leverIndex, bool isActive)
    {
        if (!isActive && activeLever != null && leverIndex >= 0 && leverIndex < levers.Length && activeLever == levers[leverIndex])
        {
            if (activeLever.showWhileInTrigger != null)
                activeLever.showWhileInTrigger.SetActive(false);
            activeLever = null;
            return;
        }

        if (isActive)
        {
            if (activeLever != null && activeLever.showWhileInTrigger != null)
                activeLever.showWhileInTrigger.SetActive(false);

            if (leverIndex >= 0 && leverIndex < levers.Length)
            {
                activeLever = levers[leverIndex];
                if (activeLever.showWhileInTrigger != null)
                    activeLever.showWhileInTrigger.SetActive(true);
            }
        }
    }
}
