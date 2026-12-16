using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class InfoPanelController : MonoBehaviour
{
    public static InfoPanelController Instance;
    public static bool IsPanelOpen = false;

    public GameObject infoPanel;
    public Transform pageContainer;   // drag PageContainer ke sini

    public GameObject buttonPrev;
    public GameObject buttonNext;
    public GameObject buttonSound;

    public AudioSource audioSource;
    public AudioClip currentSound;

    private GameObject[] currentPageInstances;
    private int currentPage = 0;

    void Awake()
    {
        Instance = this;
    }

    public void ShowPanel(GameObject[] pagePrefabs, AudioClip soundData = null)
    {
        // bersihkan halaman lama (kalau ada sisa dari hewan sebelumnya)
        foreach (Transform child in pageContainer)
        {
            Destroy(child.gameObject);
        }

        // spawn semua halaman baru, langsung disembunyikan dulu
        currentPageInstances = new GameObject[pagePrefabs.Length];
        for (int i = 0; i < pagePrefabs.Length; i++)
        {
            currentPageInstances[i] = Instantiate(pagePrefabs[i], pageContainer);
            currentPageInstances[i].SetActive(false);
        }

        currentSound = soundData;
        currentPage = 0;
        infoPanel.SetActive(true);
        IsPanelOpen = true;
        UpdateDisplay();
    }

    public void PlaySound()
    {
        if (currentSound != null)
        {
            audioSource.PlayOneShot(currentSound);
        }
    }

    public void NextPage()
    {
        if (currentPage < currentPageInstances.Length - 1)
        {
            currentPage++;
            UpdateDisplay();
        }
    }

    public void PrevPage()
    {
        if (currentPage > 0)
        {
            currentPage--;
            UpdateDisplay();
        }
    }

    void UpdateDisplay()
    {
        for (int i = 0; i < currentPageInstances.Length; i++)
        {
            currentPageInstances[i].SetActive(i == currentPage);
        }
        UpdateButtonVisibility();
    }

    void UpdateButtonVisibility()
    {
        buttonPrev.SetActive(currentPage > 0);
        buttonNext.SetActive(currentPage < currentPageInstances.Length - 1);
        buttonSound.SetActive(currentSound != null);
    }

    public void ClosePanel()
    {
        infoPanel.SetActive(false);
        IsPanelOpen = false;
    }
}