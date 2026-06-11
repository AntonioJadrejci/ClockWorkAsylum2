using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.Events;
using UnityStandardAssets.Characters.ThirdPerson;

public class NoteController : MonoBehaviour
{
    [Header("Input")]
    [SerializeField] private KeyCode closeKey;

    [Header("UI Text")]
    [SerializeField] private GameObject noteCanvas;
    [SerializeField] private TMP_Text noteTextAreaUI;

    [Space(10)]
    [SerializeField][TextArea] private string noteText;

    [Space(10)]
    [SerializeField] private UnityEvent openEvent;

    private bool isOpen = false;

    public void ShowNote()
    {
        noteTextAreaUI.text = noteText;
        noteCanvas.SetActive(true);
        openEvent.Invoke();
        isOpen = true;
    }

    public void HideNote()
    {
        noteCanvas.SetActive(false);
        isOpen = false;
    }

    private void Update()
    {
        if (isOpen && Input.GetKeyDown(closeKey))
        {
            HideNote();
        }
    }
}
