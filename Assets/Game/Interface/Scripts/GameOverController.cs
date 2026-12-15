using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverController : MonoBehaviour
{
    [Header("GameOver_panel")]
    [SerializeField] private GameObject _gameOverPanel;

    [SerializeField] private int targetSceneIndex;

    public void TriggerGameOver()
    {
        Time.timeScale = 0f;
        _gameOverPanel.SetActive(true);
        _gameOverPanel.transform.SetAsLastSibling();
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void LoadNextScene()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(targetSceneIndex);
    }


}
