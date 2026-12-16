using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HelpPanelController : MonoBehaviour
{
    public GameObject helpPanel;

    public void OpenHelp()
    {
        helpPanel.SetActive(true);
    }

    public void CloseHelp()
    {
        helpPanel.SetActive(false);
    }
}