using UnityEngine;

public class MainMenuButtonManager : MonoBehaviour
{
    [SerializeField] MainMenuManager.MainMenuButtons _buttonType;

    public void buttonClicked()
    {
        MainMenuManager._.MainMenuButtonClicked(_buttonType);
    }
}
