using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewQuestion", menuName = "Quiz/Question")]
public class QuestionData : ScriptableObject
{
    [TextArea(2, 5)]
    public string questionText;

    public string[] answers = new string[4];
    public int correctAnswerIndex; 

    public Sprite questionImage;   
    public AudioClip questionAudio; 
}
