using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    [Header("index_game_scene")]
    [SerializeField] private int targetSceneIndex;

    public void LoadNextScene()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(targetSceneIndex);
    }
}