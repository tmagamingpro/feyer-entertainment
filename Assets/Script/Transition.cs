using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Transition : MonoBehaviour
{
    [SerializeField] Transform targetTransform;
    [SerializeField] float duration;

    bool isMoving;

    public void Move()
    {
        MoveThen(null);
    }

    public void MoveThenLoadScene(int sceneBuildIndex)
    {
        MoveThen(() => SceneManager.LoadSceneAsync(sceneBuildIndex));
    }

    public void MoveThenLoadScene(string sceneName, GameObject worldContentToHide = null)
    {
        MoveThen(() =>
        {
            if (worldContentToHide != null)
            {
                worldContentToHide.SetActive(false);
            }
            SceneManager.LoadScene(sceneName);
        });
    }

    public void MoveThen(Action onComplete)
    {
        if (targetTransform == null)
        {
            Debug.LogError("Target Transform belum diatur.", this);
            return;
        }

        if (isMoving)
        {
            return;
        }

        isMoving = true;

        RectTransform rectTransform = GetComponent<RectTransform>();
        RectTransform targetRectTransform = targetTransform as RectTransform;

        LTDescr tween;

        if (rectTransform != null && targetRectTransform != null)
        {
            tween = LeanTween.move(rectTransform, targetRectTransform.anchoredPosition, duration);
        }
        else
        {
            tween = LeanTween.move(gameObject, targetTransform.position, duration);
        }

        tween.setOnComplete(() =>
        {
            isMoving = false;
            onComplete?.Invoke();
        });
    }
}
