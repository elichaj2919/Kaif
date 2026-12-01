#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;
using UnityEngine.SceneManagement;

public class Menu : MonoBehaviour
{
    public void StartGame()
    {
        LoadScene(1);
    }

    public void LoadScene(int index)
    {
        SceneManager.LoadScene(index);
    }
    
    
 public void RestartGame()
 {
      int sceneIndex = SceneManager.GetActiveScene().buildIndex;
      SceneManager.LoadScene(sceneIndex);
 }

 public void QuitGame()
 {
     #if UNITY_EDITOR
     EditorApplication.isPlaying = false;
     #else
     Application.Quit();
     #endif
 }
}
