using Starter.Shooter;
using UnityEngine;
using TMPro;

public class ScoreUI : MonoBehaviour
{
    public TextMeshProUGUI RedScoreText;
    public TextMeshProUGUI BlueScoreText;

    private GameManager _gameManager;

    private void Start()
    {
        _gameManager = FindObjectOfType<GameManager>();

        if (_gameManager != null)
        {
            // Suscribirse al evento de cambio de puntaje
            _gameManager.OnScoreChanged += UpdateScoreUI;

            // Mostrar puntaje inicial
            UpdateScoreUI(_gameManager.RedTeamScore, _gameManager.BlueTeamScore);
        }
    }

    private void OnDestroy()
    {
        if (_gameManager != null)
        {
            _gameManager.OnScoreChanged -= UpdateScoreUI;
        }
    }

    private void UpdateScoreUI(int redScore, int blueScore)
    {
        RedScoreText.text = $"Red: {redScore}";
        BlueScoreText.text = $"Blue: {blueScore}";
    }
}