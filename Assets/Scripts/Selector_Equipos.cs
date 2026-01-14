using System.Collections.Generic;
using UnityEngine;

public class Selector_Equipos : MonoBehaviour
{
    public static Selector_Equipos Instance;

    [Header("Player")]
    public GameObject playerPrefab;

    [Header("Spawns")]
    public Transform[] blueSpawns;
    public Transform[] redSpawns;

    private List<GameObject> bluePlayers = new List<GameObject>();
    private List<GameObject> redPlayers = new List<GameObject>();
    private void Start()
    {
        // Spawn automáticamente al jugador que viene del menú
        if (Equipos.SelectedTeam != Team.None)
        {
            Debug.Log("Equipo seleccionado en menú: " + Equipos.SelectedTeam);
            SelectTeam(Equipos.SelectedTeam);

            // Limpiar la selección para evitar errores si vuelve al menú
            Equipos.SelectedTeam = Team.None;
        }
    }
    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    public void SelectTeam(Team team)
    {
        if (!CanJoinTeam(team))
        {
            Debug.Log("El equipo está lleno");
            return;
        }

        Transform spawn = GetSpawnPoint(team);
        GameObject player = Instantiate(playerPrefab, spawn.position, Quaternion.identity);

       // player.GetComponent<Player>().team = team;
        RegisterPlayer(player, team);
        Debug.Log("<color=green>Jugador instanciado en equipo: " + team + 
                  " | Spawn usado: " + spawn.name + 
                  " | Azul count: " + bluePlayers.Count + 
                  " | Rojo count: " + redPlayers.Count + "</color>");
    }

    bool CanJoinTeam(Team team)
    {
        return team == Team.Blue ? bluePlayers.Count < 3 : redPlayers.Count < 3;
    }

    Transform GetSpawnPoint(Team team)
    {
        return team == Team.Blue
            ? blueSpawns[bluePlayers.Count]
            : redSpawns[redPlayers.Count];
    }

    void RegisterPlayer(GameObject player, Team team)
    {
        if (team == Team.Blue)
            bluePlayers.Add(player);
        else
            redPlayers.Add(player);
    }
}   