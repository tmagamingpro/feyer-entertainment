using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimalClick : MonoBehaviour
{
    public GameObject[] pagePrefabs;
    public AudioClip sounds;

    void OnMouseDown()
    {
        if (InfoPanelController.IsPanelOpen) return;

        InfoPanelController.Instance.ShowPanel(pagePrefabs, sounds);
        ProgressTracker.Instance.MarkAsClicked(gameObject.name);
    }
}