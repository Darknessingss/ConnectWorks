using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    [SerializeField] private int targetSceneIndex;
    [SerializeField] private GameObject screen;
    [SerializeField] private RectTransform progress;
    [SerializeField] private RectTransform emblem;
    [SerializeField] private CanvasGroup navigation;

    public void LoadNextScene()
    {
        Time.timeScale = 1f;
        if (!screen)
        {
            SceneManager.LoadScene(targetSceneIndex);
            return;
        }

        if (!screen.activeSelf) StartCoroutine(LoadGame());
    }

    private IEnumerator LoadGame()
    {
        navigation.interactable = false;
        screen.SetActive(true);
        progress.localScale = new Vector3(0, 1, 1);
        yield return null;

        var operation = SceneManager.LoadSceneAsync(targetSceneIndex);
        operation.allowSceneActivation = false;
        float elapsed = 0;
        while (elapsed < 3f || operation.progress < 0.9f)
        {
            elapsed += Time.unscaledDeltaTime;
            float fraction = Mathf.Min(elapsed / 3f, operation.progress / 0.9f);
            progress.localScale = new Vector3(fraction, 1, 1);
            emblem.localRotation = Quaternion.Euler(0, 0, 45f - elapsed * 90f);
            yield return null;
        }
        operation.allowSceneActivation = true;
    }
}
