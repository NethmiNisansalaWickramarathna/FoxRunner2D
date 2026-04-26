using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro; // Meka aniwarenma danna TextMeshPro use karanna

public class MenuController : MonoBehaviour
{
    // Inspector eken meka connect karanna ona
    public TextMeshProUGUI bestScoreText;

    void Start()
    {
        // High score eka load karagannawa
        float savedBest = PlayerPrefs.GetFloat("BestScore", 0);

        // Text eka update karanawa (String concatenation ekka)
        if (bestScoreText != null)
        {
            bestScoreText.text = "Best Score: " + Mathf.Round(savedBest).ToString();
        }
    }

    public void PlayGame()
    {
        SceneManager.LoadScene("GameScene");
    }

    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("Game Quitted!");
    }
}