using UnityEngine;

public class QuitGameButton : MonoBehaviour
{
    public void Exit()
    {
        Debug.Log("Выход из игры");
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif

    }
}