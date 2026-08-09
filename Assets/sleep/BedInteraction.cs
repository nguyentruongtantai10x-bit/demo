using System.Collections.Generic;
using UnityEngine;

public class BedInteraction : MonoBehaviour
{
    private readonly List<Bed> bedsInRange =
        new List<Bed>();

    private Bed currentBed;

    private void Update()
    {
        UpdateCurrentBed();

        if (currentBed == null)
            return;

        if (Input.GetKeyDown(KeyCode.E))
        {
            if (SleepMenu.Instance == null)
            {
                Debug.LogError(
                    "BedInteraction: SleepMenu NULL!"
                );

                return;
            }

            currentBed.Interact();
        }
    }

    private void UpdateCurrentBed()
    {
        bedsInRange.RemoveAll(
            bed => bed == null
        );

        if (bedsInRange.Count == 0)
        {
            currentBed = null;

            return;
        }

        float closestDistance =
            Mathf.Infinity;

        Bed closestBed = null;

        foreach (Bed bed in bedsInRange)
        {
            if (!bed.CanSleep)
                continue;

            float distance =
                Vector2.Distance(
                    transform.position,
                    bed.transform.position
                );

            if (distance < closestDistance)
            {
                closestDistance =
                    distance;

                closestBed =
                    bed;
            }
        }

        currentBed =
            closestBed;
    }

    private void OnTriggerEnter2D(
        Collider2D other)
    {
        Bed bed =
            other.GetComponent<Bed>();

        if (bed == null)
            return;

        if (!bedsInRange.Contains(bed))
        {
            bedsInRange.Add(bed);

            Debug.Log(
                $"Đã vào vùng giường: {bed.gameObject.name}"
            );
        }
    }

    private void OnTriggerExit2D(
        Collider2D other)
    {
        Bed bed =
            other.GetComponent<Bed>();

        if (bed == null)
            return;

        if (bedsInRange.Contains(bed))
        {
            bedsInRange.Remove(bed);

            Debug.Log(
                $"Rời khỏi vùng giường: {bed.gameObject.name}"
            );
        }

        UpdateCurrentBed();
    }
}