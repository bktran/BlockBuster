using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class StartMenu : MonoBehaviour
{
    [SerializeField] private string gameSceneName = "GameScene"; 

    public void OnPointerClick(PointerEventData eventData)
    {
        Debug.Log("Clicked" + gameSceneName);
        SceneManager.LoadScene(gameSceneName);
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
