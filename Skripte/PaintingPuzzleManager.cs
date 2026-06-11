using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PaintingPuzzleManager : MonoBehaviour
{
    [Header("Step 1: Ključ")]
    public GameObject keyObject;
    public AudioClip keyPickupSound;
    private bool hasKey = false;

    [Tooltip("Objekt koji će se pojaviti kada se pokupi ključ")]
    public GameObject objectToShowOnKeyPickup;

    [Header("UI Prompt za ključ")]
    public GameObject keyUIPrompt; 
    public float keyPromptDistance = 2f;

    [Header("Step 2: Lokot & Resetka")]
    public GameObject lockedGate;
    public AudioClip unlockSound;
    private bool gateUnlocked = false;

    [Header("Step 3: Slika (koju korisnik uzima)")]
    public GameObject paintingToPickup;
    public AudioClip paintingPickupSound;
    private bool hasPainting = false;

    [Header("Step 4: Mjesto za sliku na zidu")]
    public GameObject paintingPlaceOnWall;
    public GameObject paintingPlacedOnWall;
    public AudioClip paintingPlaceSound;
    private bool paintingPlaced = false;

    [Header("Finalni efekti nakon postavljanja slike")]
    public AudioClip finalEffectSound;
    public GameObject objectToEnableCollider;
    public GameObject objectToShow;

    private AudioSource audioSource;

    void Start()
    {
        audioSource = gameObject.AddComponent<AudioSource>();

        if (paintingPlacedOnWall != null)
            paintingPlacedOnWall.SetActive(false);

        if (objectToShow != null)
            objectToShow.SetActive(false);

        if (objectToShowOnKeyPickup != null)
            objectToShowOnKeyPickup.SetActive(false);

        if (keyUIPrompt != null)
            keyUIPrompt.SetActive(false);
    }

    void Update()
    {
        HandleKeyUIPrompt();

        if (Input.GetKeyDown(KeyCode.E))
        {
            TryPickupKey();
            TryUnlockGate();
            TryPickupPainting();
            TryPlacePainting();
        }
    }

    void HandleKeyUIPrompt()
    {
        if (keyUIPrompt == null || keyObject == null) return;

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null) return;

        
        if (keyObject.activeSelf && Vector3.Distance(player.transform.position, keyObject.transform.position) <= keyPromptDistance)
        {
            keyUIPrompt.SetActive(true);
        }
        else
        {
            keyUIPrompt.SetActive(false);
        }
    }

    void TryPickupKey()
    {
        if (keyObject.activeSelf && IsPlayerNear(keyObject))
        {
            hasKey = true;
            PlaySound(keyPickupSound);
            keyObject.SetActive(false);
            Debug.Log("🔑 Key picked up!");

            if (objectToShowOnKeyPickup != null)
                objectToShowOnKeyPickup.SetActive(true);

            if (keyUIPrompt != null)
                keyUIPrompt.SetActive(false);
        }
    }

    void TryUnlockGate()
    {
        if (!gateUnlocked && hasKey && IsPlayerNear(lockedGate))
        {
            gateUnlocked = true;
            PlaySound(unlockSound);
            lockedGate.SetActive(false);
            Debug.Log("🚪 Gate unlocked!");
        }
    }

    void TryPickupPainting()
    {
        if (!hasPainting && gateUnlocked && paintingToPickup.activeSelf && IsPlayerNear(paintingToPickup))
        {
            hasPainting = true;
            PlaySound(paintingPickupSound);
            paintingToPickup.SetActive(false);
            Debug.Log("🖼️ Painting picked up!");
        }
    }

    void TryPlacePainting()
    {
        if (!paintingPlaced && hasPainting && IsPlayerNear(paintingPlaceOnWall))
        {
            paintingPlaced = true;

            if (paintingPlacedOnWall != null)
                paintingPlacedOnWall.SetActive(true);

            PlaySound(paintingPlaceSound);
            Debug.Log("🧩 Painting placed on the wall!");

            if (finalEffectSound != null)
                PlaySound(finalEffectSound);

            if (objectToEnableCollider != null)
            {
                Collider col = objectToEnableCollider.GetComponent<Collider>();
                if (col != null)
                    col.isTrigger = true;
            }

            if (objectToShow != null)
                objectToShow.SetActive(true);
        }
    }

    bool IsPlayerNear(GameObject target)
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null && target != null)
        {
            float distance = Vector3.Distance(player.transform.position, target.transform.position);
            return distance < 2f;
        }
        return false;
    }

    void PlaySound(AudioClip clip)
    {
        if (clip != null)
            audioSource.PlayOneShot(clip);
    }
}
