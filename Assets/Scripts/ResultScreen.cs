using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

/// <summary>Shows the round result ("P1 WINS" / "P2 WINS" / "DRAW") with Restart and Menu buttons.</summary>
public class ResultScreen : MonoBehaviour, IRoundListener
{
    [SerializeField] private RoundManager roundManager;
    [SerializeField] private SceneNavigator navigator;
    [SerializeField] private GameObject panel;
    [SerializeField] private TMP_Text resultText;
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private Button restartButton;
    [SerializeField] private Button menuButton;

    private void Awake()
    {
        restartButton.onClick.AddListener(roundManager.StartRound);
        menuButton.onClick.AddListener(navigator.LoadMainMenu);
    }

    private void OnDestroy()
    {
        restartButton.onClick.RemoveListener(roundManager.StartRound);
        menuButton.onClick.RemoveListener(navigator.LoadMainMenu);
    }

    public void OnRoundStarted()
    {
        panel.SetActive(false);
    }

    public void OnRoundEnded(RoundResult result)
    {
        resultText.text = GetResultLabel(result.Outcome);
        scoreText.text = $"{result.Player1Score} : {result.Player2Score}";
        panel.SetActive(true);
        if (EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(restartButton.gameObject);
        }
    }

    private static string GetResultLabel(RoundOutcome outcome)
    {
        switch (outcome)
        {
            case RoundOutcome.Player1Wins: return "P1 WINS";
            case RoundOutcome.Player2Wins: return "P2 WINS";
            default: return "DRAW";
        }
    }
}
