using Fusion;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Starter.Shooter
{
    /// <summary>
    /// Main UI script for Shooter sample, minimal version without chicken count and UI sounds.
    /// </summary>
    public class UIShooter : MonoBehaviour
    {
        [Header("References")]
        public GameManager GameManager;
        public CanvasGroup CanvasGroup;
        public TextMeshProUGUI BestHunter;
        public GameObject AliveGroup;
        public GameObject DeathGroup;
        public Image[] HealthIndicators;
        public CanvasGroup HitIndicator;

        private int _lastHealth = -1;
        private PlayerRef _bestHunter;

        private void OnEnable()
        {
            BestHunter.gameObject.SetActive(false);
        }

        private void Update()
        {
            // Fadeout hit indicator
            HitIndicator.alpha = Mathf.Lerp(HitIndicator.alpha, 0f, Time.deltaTime * 2f);

            var player = GameManager.LocalPlayer;
            if (player == null)
            {
                CanvasGroup.alpha = 0f;
                return;
            }

            // Update best hunter display
            if (_bestHunter != GameManager.BestHunter)
            {
                _bestHunter = GameManager.BestHunter;

                var hunterObject = GameManager.Runner.GetPlayerObject(_bestHunter);
                BestHunter.text = hunterObject != null ? hunterObject.GetComponent<Player>().Nickname : string.Empty;
                BestHunter.gameObject.SetActive(hunterObject != null);
            }

            // Update health
            if (_lastHealth != player.Health.CurrentHealth)
            {
                bool isAlive = player.Health.IsAlive;

                // Show hit indicator when health decreases
                if (_lastHealth > player.Health.CurrentHealth)
                {
                    HitIndicator.alpha = 1f;
                }

                _lastHealth = player.Health.CurrentHealth;

                AliveGroup.SetActive(isAlive);
                DeathGroup.SetActive(!isAlive);

                for (int i = 0; i < HealthIndicators.Length; i++)
                {
                    HealthIndicators[i].enabled = _lastHealth > i;
                }
            }

            // Always show UI if player exists
            CanvasGroup.alpha = 1f;
        }
    }
}