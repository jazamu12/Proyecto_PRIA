using Starter.Shooter;
using UnityEngine;
using TMPro;
using System.Collections;

namespace Starter.Shooter
{
    public class UIScore : MonoBehaviour
    {
        [Header("UI References")]
        public TextMeshProUGUI RedScoreText;
        public TextMeshProUGUI BlueScoreText;

        private GameManager _gameManager;

        private void Start()
        {
            StartCoroutine(WaitForGameManager());
        }

        private IEnumerator WaitForGameManager()
        {
            // Esperar hasta que el GameManager esté spawneado y listo
            yield return new WaitForSeconds(0.5f);

            _gameManager = FindObjectOfType<GameManager>();

            // Esperar hasta que el GameManager sea válido
            while (_gameManager == null || _gameManager.Object == null || !_gameManager.Object.IsValid)
            {
                yield return new WaitForSeconds(0.1f);
                _gameManager = FindObjectOfType<GameManager>();
            }

            Debug.Log("[UIScore] GameManager encontrado y válido");

            // Suscribirse al evento de cambio de puntuación
            _gameManager.ScoreUpdated += OnScoreChanged;

            // Mostrar puntuación inicial
            OnScoreChanged(_gameManager.RedTeamScore, _gameManager.BlueTeamScore);
        }

        private void OnDestroy()
        {
            // Desuscribirse del evento al destruir el objeto
            if (_gameManager != null)
            {
                _gameManager.ScoreUpdated -= OnScoreChanged;
            }
        }

        private void OnScoreChanged(int redScore, int blueScore)
        {
            // Actualizar los textos en pantalla
            if (RedScoreText != null)
            {
                RedScoreText.text = $"Red: {redScore}";
            }

            if (BlueScoreText != null)
            {
                BlueScoreText.text = $"Blue: {blueScore}";
            }

            Debug.Log($"[UIScore] Puntuaciones actualizadas - Red: {redScore}, Blue: {blueScore}");
        }
    }
}