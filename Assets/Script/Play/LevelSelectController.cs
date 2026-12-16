using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems; 

public class LevelSelectController : MonoBehaviour
{
    public Button buttonLevel2;
    public Button buttonLevel3;

    void OnEnable()
    {
        buttonLevel2.interactable = PlayerPrefs.GetInt("Level2Unlocked", 0) == 1;
        buttonLevel3.interactable = PlayerPrefs.GetInt("Level3Unlocked", 0) == 1;
    }

    public void OnLevel1ButtonPressed()
    {
        SceneManager.LoadScene("Level1"); 
    }

    public void OnLevel2ButtonPressed()
    {
        SceneManager.LoadScene("Level2");
    }

    public void OnLevel3ButtonPressed()
    {
        SceneManager.LoadScene("Level3");
    }

    public void CloseLevelSelect()
    {
        EventSystem.current.SetSelectedGameObject(null);  
        gameObject.SetActive(false);
    }
}
