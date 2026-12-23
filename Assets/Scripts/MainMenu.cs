using UnityEngine;

public class MainMenu : MonoBehaviour
{
    public void OnQuit()
    {
        Debug.Log("Quit ran");
        Application.Quit();
    }
}
