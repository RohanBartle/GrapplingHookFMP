using UnityEngine;
using UnityEngine.UIElements;

public class TitleScreenController : MonoBehaviour
{
    private VisualElement _root;
    private Button _startBTN;


    void Awake()
    {
        _root = GetComponent<UIDocument>().rootVisualElement;
        _startBTN = _root.Q<Button>("Start");
    }

    // + is a Positive Value and is declared as the method of enabled

    void OnEnable()
    {
        _startBTN.clicked += StartNewGame;
    }

    // - is a Negative Value and is declared as the method of disable

    void OnDisable()
    {
        _startBTN.clicked -= StartNewGame;
    }

    void StartNewGame()
    {
        Debug.Log("New Game has been started!");
        GameManager.Instance.StartNewGame();
    }
}