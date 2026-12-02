using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BiomeIntroController : MonoBehaviour
{
    public SceneEntryTransition awan1;
    public SceneEntryTransition awan2;
    public GameObject buttonBack;

    private int awanSelesai = 0;

    public GameObject worldContent;    
    public Transition transitionAwan1;    
    public Transition transitionAwan2;   


    void Start()
    {
        buttonBack.SetActive(false); 

        awan1.MoveThen(OnSatuAwanSelesai);
        awan2.MoveThen(OnSatuAwanSelesai);
    }

    void OnSatuAwanSelesai()
    {
        awanSelesai++;
        if (awanSelesai >= 2)
        {
            buttonBack.SetActive(true);
        }
    }

    public void BackToMainMenu()
    {
        transitionAwan1.MoveThenLoadScene("Main Menu", worldContent);
        transitionAwan2.Move();
    }
}
