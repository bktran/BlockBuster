using UnityEngine;
using UnityEngine.SceneManagement;

public class StartButton : MonoBehaviour
{
    [SerializeField] private string gameSceneName = "GameScene";

    public void LoadGame()
    {
        Debug.Log("LoadGame triggered"); 
        SceneManager.LoadScene(gameSceneName);
    }
}