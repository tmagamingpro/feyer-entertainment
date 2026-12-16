using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance;

    public AudioSource sfxSource;
    public AudioClip clickSound;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // supaya tidak hancur saat ganti scene
        }
        else
        {
            Destroy(gameObject); // cegah duplikat kalau scene di-reload
        }
    }

    public void PlayClick()
    {
        sfxSource.PlayOneShot(clickSound);
    }
}