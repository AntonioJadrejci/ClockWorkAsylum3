using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class UIButtonToggle : MonoBehaviour
{
    public enum ActionType { Show, Hide, Toggle }

    [Header("Target objekt (npr. Panel)")]
    public GameObject targetObject;

    [Header("Što ovaj Button radi kad ga klikneš")]
    public ActionType action = ActionType.Show;

    [Header("Početno stanje (opcionalno)")]
    public bool setInitialStateOnStart = false;
    public bool initialActive = false;

    private Button btn;

    void Awake()
    {
        btn = GetComponent<Button>();
        btn.onClick.AddListener(HandleClick);
    }

    void Start()
    {
        if (setInitialStateOnStart && targetObject != null)
            targetObject.SetActive(initialActive);
    }

    private void HandleClick()
    {
        if (targetObject == null)
        {
            Debug.LogWarning("[UIButtonToggle] Nije postavljen targetObject.");
            return;
        }

        switch (action)
        {
            case ActionType.Show:
                targetObject.SetActive(true);
                break;
            case ActionType.Hide:
                targetObject.SetActive(false);
                break;
            case ActionType.Toggle:
                targetObject.SetActive(!targetObject.activeSelf);
                break;
        }
    }
}
