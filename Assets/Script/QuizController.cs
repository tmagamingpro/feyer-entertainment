using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class QuizController : MonoBehaviour
{
    public QuestionData[] questions; // isi 6 soal secara urut lewat Inspector
    public GameObject quizPanel; 
    public GameObject resultPanel;
    public TMP_Text resultText;
    public TMP_Text resultMessage;

    public TMP_Text questionText;
    public Image questionImage;
    public GameObject buttonSound;
    public AudioSource audioSource;
    public AudioClip correctSound; 
    public AudioClip wrongSound;

    public Button[] answerButtons; // isi 4 tombol jawaban
    public TMP_Text[] answerTexts; // isi 4 Text di dalam tombol jawaban

    public Color defaultColor = Color.white;
    public Color correctColor = Color.green;
    public Color wrongColor = Color.red;

    private int currentQuestionIndex = 0;
    private int score = 0;
    private bool answered = false;

    void Start()
    {
        ShowQuestion();
    }

    void ShowQuestion()
    {
        answered = false;
        QuestionData q = questions[currentQuestionIndex];

        questionText.text = q.questionText;

        // Tampilkan gambar kalau ada, sembunyikan kalau tidak
        if (q.questionImage != null)
        {
            questionImage.gameObject.SetActive(true);
            questionImage.sprite = q.questionImage;
        }
        else
        {
            questionImage.gameObject.SetActive(false);
        }

        // Tampilkan tombol suara kalau ada, sembunyikan kalau tidak
        buttonSound.SetActive(q.questionAudio != null);

        // Isi 4 tombol jawaban
        for (int i = 0; i < answerButtons.Length; i++)
        {
            answerTexts[i].text = q.answers[i];
            answerButtons[i].image.color = defaultColor;
            answerButtons[i].interactable = true;

            int index = i; // supaya nilai i tidak berubah pas lambda jalan belakangan
            answerButtons[i].onClick.RemoveAllListeners();
            answerButtons[i].onClick.AddListener(() => OnAnswerSelected(index));
        }
    }

    public void PlayQuestionSound()
    {
        QuestionData q = questions[currentQuestionIndex];
        if (q.questionAudio != null)
        {
            audioSource.PlayOneShot(q.questionAudio);
        }
    }

    void OnAnswerSelected(int index)
    {
        if (answered) return;
        answered = true;

        QuestionData q = questions[currentQuestionIndex];

        if (index == q.correctAnswerIndex)
        {
            answerButtons[index].image.color = correctColor;
            audioSource.PlayOneShot(correctSound);   // <-- tambahan
            score++;
        }
        else
        {
            answerButtons[index].image.color = wrongColor;
            answerButtons[q.correctAnswerIndex].image.color = correctColor;
            audioSource.PlayOneShot(wrongSound);     // <-- tambahan
        }

        foreach (Button btn in answerButtons)
        {
            btn.interactable = false;
        }

        Invoke(nameof(NextQuestion), 1.5f);
    }

    void NextQuestion()
    {
        currentQuestionIndex++;

        if (currentQuestionIndex < questions.Length)
        {
            ShowQuestion();
        }
        else
        {
            ShowResult();
        }
    }

    void ShowResult()
    {
        quizPanel.SetActive(false);
        resultPanel.SetActive(true);

        resultText.text = "Skor Kamu: " + score + "/" + questions.Length;

        // Pesan dinamis tergantung skor (opsional, sesuaikan threshold-nya)
        if (score == questions.Length)
        {
            resultMessage.text = "Sempurna! Kamu hebat!";
        }
        else if (score >= questions.Length / 2)
        {
            resultMessage.text = "Bagus! Terus belajar ya!";
        }
        else
        {
            resultMessage.text = "Yuk coba lagi, kamu pasti bisa!";
        }
    }

    public void RetryQuiz()
    {
        currentQuestionIndex = 0;
        score = 0;
        resultPanel.SetActive(false);
        quizPanel.SetActive(true);
        ShowQuestion();
    }

    public void BackToMainMenu()
    {
        StartCoroutine(BackToMainMenuRoutine());
    }

    private IEnumerator BackToMainMenuRoutine()
    {
        yield return new WaitForSeconds(2f);
        SceneManager.LoadScene(0);
    }
}