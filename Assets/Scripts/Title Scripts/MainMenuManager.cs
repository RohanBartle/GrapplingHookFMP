using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    public static MainMenuManager _;
    [SerializeField] private bool _debugMode;
    public enum MainMenuButtons { play, quit};

    [SerializeField] private string _sceneToLoadAfterClickingPlay;

    public void Awake()
    {
        if (_==null)
        {
            _ = this;

        }

        else
        {
            Debug.LogError("There are more than 1 MainMenuManager's in the scene");

        }

    }

    public void MainMenuButtonClicked(MainMenuButtons buttonClicked)
    {
        DebugMessage("Button CLicked: " + buttonClicked.ToString());
        switch (buttonClicked)
        {
            case MainMenuButtons.play:

                PlayClicked();

                break;

            case MainMenuButtons.quit:

                Quitgame();

                break;

            default:

                break;
        }
    }

    private void DebugMessage(string message)
    {
        if(_debugMode)
        {
            Debug.Log(message);
        }
    }

    public void PlayClicked()
    {
        SceneManager.LoadScene(_sceneToLoadAfterClickingPlay);
    }
    public void Quitgame()
    {

        #if UNITY_EDITOR
            
            UnityEditor.EditorApplication.ExitPlaymode();

        #else
            Application.Quit();

        #endif

    }
}
