using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelLoader : MonoBehaviour
{
    public void LoadHomeScreen()//To load home screen
    {
        SceneManager.LoadScene(0);
        AudioListener.pause = false;
    }



    public void ReLoadLevelOne()//To load level one
    {
        SceneManager.LoadScene(1);
        AudioListener.pause = false;
    }


    public void ReLoadLevelTwo()//Toloa level two
    {
        SceneManager.LoadScene(2);
        AudioListener.pause = false;
    }



    public void QuitGame()//To quit the game
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false; 
#endif
    }
}
