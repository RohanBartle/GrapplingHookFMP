using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using static UnityEngine.EventSystems.EventTrigger;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }


    void Awake()
    {
        // Static instance singleton
        if (Instance != null && Instance != this)
        {
            Debug.Log("Too many game managers, destroying spare");
            Destroy(this.gameObject);
        }
        else
        {
            Debug.Log("Game Manager initialised");
            Instance = this;
            DontDestroyOnLoad(this.gameObject);
        }
    }

    public void StartNewGame()
    {

        SceneManager.LoadScene("Tutorial");
    }
}
