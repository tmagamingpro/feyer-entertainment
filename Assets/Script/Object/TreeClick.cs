using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TreeClick : MonoBehaviour
{
    public string[] pages;

    void OnMouseDown()
    {
        if (InfoPanelController.IsPanelOpen) return;

        InfoPanelController.Instance.ShowPanel(pages);
        ProgressTracker.Instance.MarkAsClicked(gameObject.name);
    }
}