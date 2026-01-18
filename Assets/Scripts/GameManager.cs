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

        [Networked, OnChangedRender(nameof(OnScoreChanged))]
        public int RedTeamScore { get; set; }

        [Networked, OnChangedRender(nameof(OnScoreChanged))]
        public int BlueTeamScore { get; set; }

        [Networked]
        public PlayerRef BestHunter { get; set; }
        
        [Networked, OnChangedRender(nameof(OnGameEnded))]
        public NetworkBool GameEnded { get; set; }

        [Networked]
        public Team WinningTeam { get; set; }
        
        public Player LocalPlayer { get; private set; }
        public int MaxPlayersPerTeam = 3;

        private SpawnPoint[] _spawnPoints;

        // Evento para notificar cambios de puntuación
        public event System.Action<int, int> ScoreUpdated;

        [Rpc(RpcSources.All, RpcTargets.StateAuthority)]
        public void RPC_PlayerDied(Team deadPlayerTeam)
        {
            Debug.Log($"[GameManager RPC] Player died from team {deadPlayerTeam}");
            AddPointToOppositeTeam(deadPlayerTeam);
        }
        
        public void AddPointToOppositeTeam(Team deadPlayerTeam)
        {
            if (!HasStateAuthority)
                return;

            if (deadPlayerTeam == Team.Red) 
            {
                BlueTeamScore++;
                Debug.Log($"[GameManager] Blue team scored! New score: {BlueTeamScore}");
            }
            else 
            {
                RedTeamScore++;
                Debug.Log($"[GameManager] Red team scored! New score: {RedTeamScore}");
            }

            CheckVictory();
        }

        private void OnScoreChanged()
        {
            Debug.Log($"[GameManager] OnScoreChanged - Red: {RedTeamScore}, Blue: {BlueTeamScore}");
            ScoreUpdated?.Invoke(RedTeamScore, BlueTeamScore);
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

        private int GetTeamPlayerCount(Team team)
        {
            int count = 0;
            foreach (var playerRef in Runner.ActivePlayers)
            {
                var playerObject = Runner.GetPlayerObject(playerRef);
                if (playerObject != null)
                {
                    var player = playerObject.GetComponent<Player>();
                    if (player != null && player.Team == team)
                    {
                        count++;
                    }
                }
            }
            return count;
        }

        public override void Spawned()
        {
            _spawnPoints = FindObjectsOfType<SpawnPoint>(true);

            Team selectedTeam = Equipos.SelectedTeam;

            int currentTeamCount = GetTeamPlayerCount(selectedTeam);
            
            if (currentTeamCount >= MaxPlayersPerTeam)
            {
                Debug.LogWarning($"[GameManager] No puedes unirte al equipo {selectedTeam}. Está lleno ({currentTeamCount}/{MaxPlayersPerTeam})");
                
                var equipos = FindObjectOfType<Equipos>();
                if (equipos != null)
                {
                    equipos.ShowTeamFullPanel(selectedTeam);
                }
                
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

            Debug.Log($"[GameManager] Jugador unido al equipo {selectedTeam}. Total: {currentTeamCount + 1}/{MaxPlayersPerTeam}");
        }

        // Reemplaza el método GetSpawnPosition en GameManager.cs con este:

        public Vector3 GetSpawnPosition(Team team)
        {
            if (_spawnPoints == null || _spawnPoints.Length == 0)
            {
                _spawnPoints = FindObjectsOfType<SpawnPoint>(true);
            }

            // 1. Filtrar spawns del equipo correcto
            List<SpawnPoint> teamSpawns = new List<SpawnPoint>();
            foreach (var spawnPoint in _spawnPoints)
            {
                if (spawnPoint != null && 
                    spawnPoint.Team == team && 
                    spawnPoint.gameObject.activeInHierarchy)
                {
                    teamSpawns.Add(spawnPoint);
                }
            }

            if (teamSpawns.Count == 0)
            {
                Debug.LogWarning($"[GameManager] No se encontraron spawns para el equipo {team}");
                return Vector3.zero;
            }

            // 2. Intentar encontrar un spawn disponible
            List<SpawnPoint> availableSpawns = new List<SpawnPoint>();
            foreach (var spawn in teamSpawns)
            {
                if (spawn.IsAvailable())
                {
                    availableSpawns.Add(spawn);
                }
            }

            SpawnPoint selectedSpawn;

            // 3. Si hay spawns disponibles, usar uno de ellos
            if (availableSpawns.Count > 0)
            {
                selectedSpawn = availableSpawns[Random.Range(0, availableSpawns.Count)];
                Debug.Log($"[GameManager] Spawn disponible encontrado: {selectedSpawn.gameObject.name}");
            }
            else
            {
                // 4. Si todos están ocupados, usar el que hace más tiempo que se usó
                selectedSpawn = teamSpawns[0];
                Debug.LogWarning($"[GameManager] Todos los spawns ocupados, usando el menos reciente: {selectedSpawn.gameObject.name}");
            }

            // 5. Marcar el spawn como usado
            selectedSpawn.MarkAsUsed();

            // 6. Obtener posición dentro del radio
            return selectedSpawn.GetSpawnPosition();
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
            LocalPlayer = null;
        }

        private void EndGame(Team winningTeam)
        {
            if (!HasStateAuthority)
                return;

            WinningTeam = winningTeam;
            GameEnded = true;
            
            RPC_EndGameForAll(winningTeam);
        }

        [Rpc(RpcSources.StateAuthority, RpcTargets.All)]
        private void RPC_EndGameForAll(Team winningTeam)
        {
            Debug.Log($"[GameManager RPC] RPC_EndGameForAll called for {winningTeam} team on {(Runner.IsServer ? "HOST" : "CLIENT")} - LocalPlayer: {Runner.LocalPlayer}");
            
            WinningTeam = winningTeam;
            
            ShowVictoryPanel();

            // Desactivar todos los jugadores
            foreach (var player in FindObjectsOfType<Player>())
            {
                if (player.KCC != null)
                    player.KCC.SetActive(false);
                if (player.PlayerInput != null)
                    player.PlayerInput.enabled = false;
            }
            
            // Crear un GameObject temporal que sobreviva a la destrucción de Fusion
            GameObject tempObject = new GameObject("GameEndHandler");
            DontDestroyOnLoad(tempObject);
            var handler = tempObject.AddComponent<GameEndHandler>();
            handler.Initialize(5f);
        }
        
        private void OnGameEnded()
        {
            // Este método ya no se usa
        }

        private void ShowVictoryPanel()
        {
            if (VictoryCanvas == null)
            {
                VictoryCanvas = GameObject.Find("VictoryCanvas");
            }
            
            if (VictoryText == null && VictoryCanvas != null)
            {
                VictoryText = VictoryCanvas.GetComponentInChildren<TextMeshProUGUI>();
            }

            if (VictoryCanvas != null && VictoryText != null)
            {
                VictoryCanvas.SetActive(true);
                VictoryText.text = $"{WinningTeam} Team Wins!";
                Debug.Log($"[GameManager] Victory panel shown for {WinningTeam} team");
            }
            else
            {
                Debug.LogError($"[GameManager] Cannot show victory panel!");
            }
        }

        private System.Collections.IEnumerator ReturnToMainMenuCoroutine()
        {
            Debug.Log($"[GameManager] Starting ReturnToMainMenu coroutine on {(Runner.IsServer ? "HOST" : "CLIENT")} - LocalPlayer: {Runner.LocalPlayer}");
            
            // Esperar 5 segundos
            yield return new WaitForSeconds(5f);
            
            Debug.Log($"[GameManager] 5 seconds passed, disconnecting on {(Runner.IsServer ? "HOST" : "CLIENT")}");
            
            // Desbloquear cursor
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            // Buscar UIGameMenu
            var gameMenu = FindObjectOfType<Starter.UIGameMenu>();
            if (gameMenu != null)
            {
                Debug.Log($"[GameManager] Found UIGameMenu, calling Disconnect on {(Runner.IsServer ? "HOST" : "CLIENT")}");
                // Llamar a Disconnect de forma asíncrona
                gameMenu.DisconnectClicked();
            }
            else
            {
                // Fallback: recargar la escena directamente
                Debug.LogWarning("[GameManager] UIGameMenu not found, reloading scene directly");
                UnityEngine.SceneManagement.SceneManager.LoadScene(
                    UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex
                );
            }
        }
    }

    // Clase auxiliar independiente de Fusion para manejar el fin del juego
    public class GameEndHandler : MonoBehaviour
    {
        public void Initialize(float delay)
        {
            Debug.Log($"[GameEndHandler] Created and starting coroutine with {delay}s delay");
            StartCoroutine(ReturnToMenuAfterDelay(delay));
        }

        private System.Collections.IEnumerator ReturnToMenuAfterDelay(float delay)
        {
            Debug.Log($"[GameEndHandler] Waiting {delay} seconds...");
            yield return new WaitForSeconds(delay);
            
            Debug.Log("[GameEndHandler] Time's up! Returning to menu...");
            
            // Desbloquear cursor
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            // Buscar UIGameMenu
            var gameMenu = FindObjectOfType<Starter.UIGameMenu>();
            if (gameMenu != null)
            {
                Debug.Log("[GameEndHandler] Found UIGameMenu, calling Disconnect");
                gameMenu.DisconnectClicked();
            }
            else
            {
                // Fallback: recargar la escena directamente
                Debug.LogWarning("[GameEndHandler] UIGameMenu not found, reloading scene");
                UnityEngine.SceneManagement.SceneManager.LoadScene(
                    UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex
                );
            }
            
            // Destruir este objeto temporal después de usarlo
            Destroy(gameObject);
        }
    }
}