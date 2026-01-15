using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Fusion;

namespace Starter.Shooter
{
    public sealed class GameManager : NetworkBehaviour
    {
        public Player PlayerPrefab;

        [Networked] public PlayerRef BestHunter { get; set; }
        public Player LocalPlayer { get; private set; }

        public int MaxPlayersPerTeam = 3;

        private SpawnPoint[] _spawnPoints;

        // Conteo de jugadores por equipo
        private Dictionary<Team, int> _teamCounts = new Dictionary<Team, int>()
        {
            { Team.Red, 0 },
            { Team.Blue, 0 }
        };

        public override void Spawned()
        {
            _spawnPoints = FindObjectsOfType<SpawnPoint>();

            Team selectedTeam = Equipos.SelectedTeam;

            // Revisar si el equipo ya está lleno
            if (_teamCounts[selectedTeam] >= MaxPlayersPerTeam)
            {
                Debug.Log($"No se puede spawnear en {selectedTeam}, equipo lleno.");
                return;
            }

            // Spawnear jugador
            LocalPlayer = Runner.Spawn(
                PlayerPrefab,
                GetSpawnPosition(selectedTeam),
                Quaternion.identity,
                Runner.LocalPlayer
            );

            Runner.SetPlayerObject(Runner.LocalPlayer, LocalPlayer.Object);

            // Incrementar conteo del equipo
            _teamCounts[selectedTeam]++;
        }

        // Obtener spawn por equipo
        public Vector3 GetSpawnPosition(Team team)
        {
            var teamSpawns = _spawnPoints.Where(sp => sp.Team == team).ToArray();
            if (teamSpawns.Length == 0)
            {
                Debug.LogWarning($"No hay spawn points para el equipo {team}");
                return Vector3.zero;
            }

            var spawnPoint = teamSpawns[Random.Range(0, teamSpawns.Length)];
            var offset = Random.insideUnitCircle * spawnPoint.Radius;
            return spawnPoint.transform.position + new Vector3(offset.x, 0f, offset.y);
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
                Team team = LocalPlayer.Team; // Asumiendo que Player tiene Team
                _teamCounts[team]--;
            }

            LocalPlayer = null;
        }
    }
}