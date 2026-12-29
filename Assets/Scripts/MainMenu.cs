using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private SceneNavigator navigator;
    [SerializeField] private Button startButton;
    [SerializeField] private Button quitButton;

    private void Awake()
    {
        startButton.onClick.AddListener(navigator.LoadGame);
        quitButton.onClick.AddListener(navigator.Quit);
    }

    private void Start()
    {
        if (EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(startButton.gameObject);
        }
    }

    private void OnDestroy()
    {
        startButton.onClick.RemoveListener(navigator.LoadGame);
        quitButton.onClick.RemoveListener(navigator.Quit);
    }
}
