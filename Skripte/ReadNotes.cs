using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityStandardAssets.Characters.FirstPerson;

public class ReadNotes : MonoBehaviour
{
    public GameObject player;
    public GameObject noteUI;
    public GameObject hud;
    public GameObject inv;
    public GameObject pickUpText;
    public AudioSource pickUpSound;

    private bool inReach = false;
    private bool noteOpen = false;

    void Start()
    {
        noteUI.SetActive(false);
        pickUpText.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        if (inReach && Input.GetKeyDown(KeyCode.F))
        {
            OpenNote();
        }

        if (noteOpen && Input.GetKeyDown(KeyCode.Escape))
        {
            CloseNote();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Reach"))
        {
            inReach = true;
            pickUpText.SetActive(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Reach"))
        {
            inReach = false;
            pickUpText.SetActive(false);
        }
    }

    public void OpenNote()
    {
        noteUI.SetActive(true);
        pickUpText.SetActive(false);
        pickUpSound.Play();

        hud.SetActive(false);
        inv.SetActive(false);
        player.GetComponent<FirstPersonController>().enabled = false;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        noteOpen = true;
    }

    public void CloseNote()
    {
        noteUI.SetActive(false);
        hud.SetActive(true);
        inv.SetActive(true);
        player.GetComponent<FirstPersonController>().enabled = true;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        noteOpen = false;
    }

    
    public void OnExitButtonClicked()
    {
        CloseNote();
    }
}
