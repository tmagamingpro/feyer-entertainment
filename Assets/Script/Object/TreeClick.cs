using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TreeClick : MonoBehaviour
{
    public GameObject[] pagePrefabs;

    void OnMouseDown()
    {
        if (InfoPanelController.IsPanelOpen) return;

        InfoPanelController.Instance.ShowPanel(pagePrefabs);
        ProgressTracker.Instance.MarkAsClicked(gameObject.name);
    }
}