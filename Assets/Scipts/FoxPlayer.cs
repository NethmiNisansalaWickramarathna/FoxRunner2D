using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class FoxPlayer : MonoBehaviour
{
    [Header("Movement Settings")]
    public float jumpForce = 12f;
    private Rigidbody2D rb;
    private bool isGrounded;

    [Header("UI Panels")]
    public GameObject hudPanel;
    public GameObject gameOverPanel;

    [Header("HUD Text Elements")]
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI bestScoreText;
    public TextMeshProUGUI coinsText;

    [Header("Game Over Board Elements")]
    public TextMeshProUGUI finalScoreText;
    public TextMeshProUGUI boardBestText;

    private float score = 0;
    private int currentCoins = 0;
    private bool isGameOver = false;

    // Star Power
    private bool isStarActive = false;
    private float starTimer = 0;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        Time.timeScale = 1;

        if (hudPanel != null) hudPanel.SetActive(true);
        if (gameOverPanel != null) gameOverPanel.SetActive(false);

        // Data Load kirima
        float savedBest = PlayerPrefs.GetFloat("BestScore", 0);
        currentCoins = PlayerPrefs.GetInt("TotalCoins", 0);

        if (bestScoreText != null) bestScoreText.text = "Best: " + Mathf.Round(savedBest).ToString();
        if (coinsText != null) coinsText.text = "Coins: " + currentCoins.ToString();
    }

    void Update()
    {
        if (isGameOver) return;

        // Jump (No Sound here as requested)
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            isGrounded = false;
        }

        // Score Update
        score += Time.deltaTime * 10;
        if (scoreText != null) scoreText.text = "Score: " + Mathf.Round(score).ToString();

        // Star Power Visual
        if (isStarActive)
        {
            starTimer -= Time.deltaTime;
            GetComponent<SpriteRenderer>().color = Color.yellow;
            if (starTimer <= 0)
            {
                isStarActive = false;
                GetComponent<SpriteRenderer>().color = Color.white;
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Obstacle"))
        {
            // AudioManager call kirima
            if (AudioManager.instance != null)
                AudioManager.instance.PlaySFX(AudioManager.instance.hitSound);

            GameOverAction();
        }
        else if (other.CompareTag("Coin"))
        {
            if (AudioManager.instance != null)
                AudioManager.instance.PlaySFX(AudioManager.instance.coinSound);

            int amount = isStarActive ? 2 : 1;
            currentCoins += amount;
            PlayerPrefs.SetInt("TotalCoins", currentCoins);
            if (coinsText != null) coinsText.text = "Coins: " + currentCoins.ToString();
            Destroy(other.gameObject);
        }
        else if (other.CompareTag("Star"))
        {
            if (AudioManager.instance != null)
                AudioManager.instance.PlaySFX(AudioManager.instance.starSound);

            isStarActive = true;
            starTimer = 5f;
            Destroy(other.gameObject);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground")) isGrounded = true;
    }

    public void GameOverAction()
    {
        isGameOver = true;
        Time.timeScale = 0;

        float finalScore = Mathf.Round(score);
        float savedBest = PlayerPrefs.GetFloat("BestScore", 0);

        if (finalScore > savedBest)
        {
            savedBest = finalScore;
            PlayerPrefs.SetFloat("BestScore", savedBest);
            PlayerPrefs.Save();
        }

        if (finalScoreText != null) finalScoreText.text = "Score: " + finalScore.ToString();
        if (boardBestText != null) boardBestText.text = "Best: " + Mathf.Round(savedBest).ToString();

        if (hudPanel != null) hudPanel.SetActive(false);
        if (gameOverPanel != null) gameOverPanel.SetActive(true);
    }

    public void RestartGame() { SceneManager.LoadScene(SceneManager.GetActiveScene().name); }
    public void QuitGame() { Application.Quit(); }
}