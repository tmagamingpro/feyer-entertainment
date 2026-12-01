using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProgressTracker : MonoBehaviour
{
    public static ProgressTracker Instance;
    public int totalObjectsToClick; 
    public string unlockKey;
    private HashSet<string> clickedObjects = new HashSet<string>();

    void Awake()
    {
        Instance = this;
    }

    public void MarkAsClicked(string uniqueId)
    {
        if (!clickedObjects.Contains(uniqueId))
        {
            clickedObjects.Add(uniqueId);
            CheckCompletion();
        }
    }

    void CheckCompletion()
    {
        if (clickedObjects.Count >= totalObjectsToClick)
        {
            PlayerPrefs.SetInt(unlockKey, 1);
            PlayerPrefs.Save();
            Debug.Log(unlockKey+ " Unlocked!");
        }
    }
}