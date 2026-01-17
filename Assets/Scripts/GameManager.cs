using System.Collections.Generic;
using UnityEngine;
using Fusion;
using TMPro;

namespace Starter.Shooter
{
    public sealed class GameManager : NetworkBehaviour
    {
        public int MaxScore = 30;
        public Player PlayerPrefab;
        public GameObject VictoryCanvas;
        public TextMeshProUGUI VictoryText;

        [Networked]
        public int RedTeamScore { get; set; }

        [Networked]
        public int BlueTeamScore { get; set; }

        [Networked]
        public PlayerRef BestHunter { get; set; }

        public Player LocalPlayer { get; private set; }
        public int MaxPlayersPerTeam = 3;

        private SpawnPoint[] _spawnPoints;

        public event System.Action<int, int> OnScoreChanged;

        private Dictionary<Team, int> _teamCounts = new Dictionary<Team, int>()
        {
            { Team.Red, 0 },
            { Team.Blue, 0 }
        };

        private int _lastRedScore = -1;
        private int _lastBlueScore = -1;

        public void AddPointToOppositeTeam(Team deadPlayerTeam)
        {
            // Solo incrementar si TENGO autoridad sobre MIS propiedades
            if (!HasStateAuthority)
                return;

            if (deadPlayerTeam == Team.Red) 
            {
                BlueTeamScore++;
            }
            else 
            {
                RedTeamScore++;
            }

            CheckVictory();
        }

        public override void Render()
        {
            // Detectar cambios en scores y notificar al UI
            if (_lastRedScore != RedTeamScore || _lastBlueScore != BlueTeamScore)
            {
                _lastRedScore = RedTeamScore;
                _lastBlueScore = BlueTeamScore;
                OnScoreChanged?.Invoke(RedTeamScore, BlueTeamScore);
            }
        }

        private void CheckVictory()
        {
            if (RedTeamScore >= MaxScore)
            {
                EndGame(Team.Red);
            }
            else if (BlueTeamScore >= MaxScore)
            {
                EndGame(Team.Blue);
            }
        }

        public override void Spawned()
        {
            _spawnPoints = FindObjectsOfType<SpawnPoint>(true);

            Team selectedTeam = Equipos.SelectedTeam;

            if (_teamCounts[selectedTeam] >= MaxPlayersPerTeam)
            {
                return;
            }

            LocalPlayer = Runner.Spawn(
                PlayerPrefab,
                GetSpawnPosition(selectedTeam),
                Quaternion.identity,
                Runner.LocalPlayer
            );

            LocalPlayer.Team = selectedTeam;
            Runner.SetPlayerObject(Runner.LocalPlayer, LocalPlayer.Object);

            _teamCounts[selectedTeam]++;
        }

        public Vector3 GetSpawnPosition(Team team)
        {
            if (_spawnPoints == null || _spawnPoints.Length == 0)
            {
                _spawnPoints = FindObjectsOfType<SpawnPoint>(true);
            }

            List<SpawnPoint> teamSpawns = new List<SpawnPoint>();
            foreach (var spawnPoint in _spawnPoints)
            {
                if (spawnPoint != null && spawnPoint.Team == team && spawnPoint.gameObject.activeInHierarchy)
                {
                    teamSpawns.Add(spawnPoint);
                }
            }

            if (teamSpawns.Count == 0)
            {
                return Vector3.zero;
            }

            var selectedSpawn = teamSpawns[Random.Range(0, teamSpawns.Count)];
            var offset = Random.insideUnitCircle * selectedSpawn.Radius;
            return selectedSpawn.transform.position + new Vector3(offset.x, 0f, offset.y);
        }

        public override void FixedUpdateNetwork()
        {
            BestHunter = PlayerRef.None;
            int bestHunterKills = 0;

            foreach (var playerRef in Runner.ActivePlayers)
            {
                var playerObject = Runner.GetPlayerObject(playerRef);
                var player = playerObject != null ? playerObject.GetComponent<Player>() : null;
                if (player == null) continue;

                if (player.Health.IsAlive && player.ChickenKills > bestHunterKills)
                {
                    bestHunterKills = player.ChickenKills;
                    BestHunter = player.Object.StateAuthority;
                }
            }
        }

        public override void Despawned(NetworkRunner runner, bool hasState)
        {
            if (LocalPlayer != null)
            {
                Team team = LocalPlayer.Team;
                _teamCounts[team]--;
            }
            LocalPlayer = null;
        }

        private void EndGame(Team winningTeam)
        {
            if (VictoryCanvas != null && VictoryText != null)
            {
                VictoryCanvas.SetActive(true);
                VictoryText.text = $"{winningTeam} Team Wins!";
            }

            foreach (var player in FindObjectsOfType<Player>())
            {
                player.KCC.SetActive(false);
                player.PlayerInput.enabled = false;
            }

            Invoke(nameof(RestartGame), 5f);
        }

        private void RestartGame()
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene(
                UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex
            );
        }
    }
}