using Starter.Shooter;
using UnityEngine;
using TMPro;
using System.Collections;

public class ScoreUI : MonoBehaviour
{
    public TextMeshProUGUI RedScoreText;
    public TextMeshProUGUI BlueScoreText;

    private GameManager _gameManager;

    private void Start()
    {
        StartCoroutine(WaitForGameManager());
    }

    private IEnumerator WaitForGameManager()
    {
        // Esperar hasta encontrar un GameManager válido
        yield return new WaitForSeconds(0.5f); // Dar tiempo a que spawnen los objetos

        _gameManager = FindObjectOfType<GameManager>();

        while (_gameManager == null || _gameManager.Object == null || !_gameManager.Object.IsValid)
        {
            yield return new WaitForSeconds(0.1f);
            _gameManager = FindObjectOfType<GameManager>();
        }

        Debug.Log("[ScoreUI] GameManager encontrado y listo");

        // Suscribirse al evento
        _gameManager.OnScoreChanged += UpdateScoreUI;

        // Mostrar puntaje inicial
        UpdateScoreUI(0, 0);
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
        if (RedScoreText != null)
            RedScoreText.text = $"Red: {redScore}";
        
        if (BlueScoreText != null)
            BlueScoreText.text = $"Blue: {blueScore}";
        
        Debug.Log($"[ScoreUI] Scores actualizados - Red: {redScore}, Blue: {blueScore}");
    }
}