using UnityEngine;

public class GameManager : MonoBehaviour
{
    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("Quit button pressed!"); // Only logs in Unity Editor
    }
}
