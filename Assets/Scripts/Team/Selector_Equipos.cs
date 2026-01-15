using System.Collections.Generic;
using UnityEngine;
using Fusion;
using Starter.Shooter;

public class Selector_Equipos : NetworkBehaviour
{
    
    public static Selector_Equipos Instance;

    [Header("Player")]
    public NetworkObject playerPrefab; // Prefab con NetworkObject

    [Header("Spawns")]
    public Transform[] blueSpawns;
    public Transform[] redSpawns;

    private List<Player> bluePlayers = new List<Player>();
    private List<Player> redPlayers = new List<Player>();

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    public override void Spawned()
    {
        // Solo el jugador local selecciona su equipo
        if (Equipos.SelectedTeam != Team.None && Object.HasInputAuthority)
        {
            SelectTeam(Equipos.SelectedTeam);
            Equipos.SelectedTeam = Team.None;
        }
    }

    public void SelectTeam(Team team)
    {
        if (!CanJoinTeam(team))
        {
            Debug.Log("El equipo está lleno");
            return;
        }

        // Elegir spawn según equipo y cantidad actual
        Transform spawn = GetSpawnPoint(team);

        // Spawnear el jugador en red con autoridad local
        NetworkObject playerObject = Runner.Spawn(playerPrefab, spawn.position, Quaternion.identity, Runner.LocalPlayer);

        // Obtener script Player y asignar equipo
        Player player = playerObject.GetComponent<Player>();
        player.team = team; // Suponiendo que 'team' es [Networked] en Player

        // Registrar en la lista local para UI o conteo
        RegisterPlayer(player, team);

        Debug.Log($"<color=green>Jugador instanciado en equipo: {team} | Spawn usado: {spawn.name} | Azul: {bluePlayers.Count} | Rojo: {redPlayers.Count}</color>");
    }

    private bool CanJoinTeam(Team team)
    {
        return team == Team.Blue ? bluePlayers.Count < 3 : redPlayers.Count < 3;
    }

    private Transform GetSpawnPoint(Team team)
    {
        return team == Team.Blue
            ? blueSpawns[bluePlayers.Count % blueSpawns.Length]
            : redSpawns[redPlayers.Count % redSpawns.Length];
    }

    private void RegisterPlayer(Player player, Team team)
    {
        if (team == Team.Blue)
            bluePlayers.Add(player);
        else
            redPlayers.Add(player);
    }
}