using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.EventSystems;

/// <summary>Pause on Esc (or gamepad Start) through the Input System. Freezes the game with timeScale 0.</summary>
public class PauseMenu : MonoBehaviour
{
    [SerializeField] private RoundManager roundManager;
    [SerializeField] private SceneNavigator navigator;
    [SerializeField] private GameObject panel;
    [SerializeField] private Button resumeButton;
    [SerializeField] private Button menuButton;

    private InputAction pauseAction;
    private bool isPaused;

    private void Awake()
    {
        pauseAction = new InputAction("Pause", InputActionType.Button);
        pauseAction.AddBinding("<Keyboard>/escape");
        pauseAction.AddBinding("<Gamepad>/start");

        resumeButton.onClick.AddListener(Resume);
        menuButton.onClick.AddListener(navigator.LoadMainMenu);
        panel.SetActive(false);
    }

    private void OnEnable()
    {
        pauseAction.performed += OnPausePerformed;
        pauseAction.Enable();
    }

    private void OnDisable()
    {
        pauseAction.performed -= OnPausePerformed;
        pauseAction.Disable();
        if (isPaused)
        {
            isPaused = false;
            Time.timeScale = 1f;
        }
    }

    private void OnDestroy()
    {
        resumeButton.onClick.RemoveListener(Resume);
        menuButton.onClick.RemoveListener(navigator.LoadMainMenu);
        pauseAction.Dispose();
    }

    private void OnPausePerformed(InputAction.CallbackContext context)
    {
        if (isPaused)
        {
            Resume();
        }
        else if (roundManager.State == RoundState.Running)
        {
            Pause();
        }
    }

    private void Pause()
    {
        isPaused = true;
        Time.timeScale = 0f;
        panel.SetActive(true);
        if (EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(resumeButton.gameObject);
        }
    }

    private void Resume()
    {
        isPaused = false;
        Time.timeScale = 1f;
        panel.SetActive(false);
    }
}
