using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ClockPuzzleManager : MonoBehaviour
{
    public static ClockPuzzleManager Instance;

    [Header("Satovi")]
    public List<ClockPuzzle> allClocks;
    private HashSet<ClockPuzzle> solvedClocks = new HashSet<ClockPuzzle>();

    [Header("Objekti za prikaz/sakrivanje")]
    public GameObject objectToHide;
    public GameObject objectToShow;   // prvi objekt koji se prikaže
    public GameObject objectToShow2;  // drugi objekt koji se prikaže

    [Header("Collider koji se pretvara u Trigger nakon rješenja")]
    public GameObject objectWithCollider; // objekt s postojećim BoxColliderom

    [Header("Završni zvuk")]
    public AudioClip allSolvedSound;  // MP3/WAV koji se pusti kad se svi satovi riješe
    public float allSolvedVolume = 1f;

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    // Aktivira baš taj sat, svi ostali ignoriraju input
    public void SetActiveClock(ClockPuzzle clock)
    {
        foreach (ClockPuzzle c in allClocks)
            c.isActive = false;

        clock.isActive = true;
        Debug.Log($"🕒 Activated clock: {clock.name}");
    }

    public void NotifySolved(ClockPuzzle clock)
    {
        if (!solvedClocks.Contains(clock))
            solvedClocks.Add(clock);

        Debug.Log($"Solved {solvedClocks.Count}/{allClocks.Count}");

        // Ako su svi satovi riješeni
        if (solvedClocks.Count == allClocks.Count)
        {
            Debug.Log("🎉 All clocks solved!");

            // Sakrij objekt ako je postavljen
            if (objectToHide != null)
                objectToHide.SetActive(false);

            // ✅ Prikaži oba objekta (ako su postavljena)
            if (objectToShow != null)
                objectToShow.SetActive(true);
            if (objectToShow2 != null)
                objectToShow2.SetActive(true);

            // ✅ Uključi isTrigger na odabranom objektu
            if (objectWithCollider != null)
            {
                Collider col = objectWithCollider.GetComponent<Collider>();
                if (col != null)
                {
                    col.isTrigger = true;
                    Debug.Log($"Collider on {objectWithCollider.name} is now set to TRIGGER ✅");
                }
            }

            // ✅ Pusti završni zvuk
            if (allSolvedSound != null)
                AudioSource.PlayClipAtPoint(allSolvedSound, transform.position, allSolvedVolume);
        }
    }
}