using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MainMenuController : MonoBehaviour
{
    public GameObject levelSelectPanel;

    public void OnPlayButtonPressed()
    {
        levelSelectPanel.SetActive(true);
    }
}
