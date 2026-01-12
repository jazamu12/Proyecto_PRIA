using Fusion;
using UnityEngine;

public class Spawn : MonoBehaviour
{
    public Transform[] redSpawns;
    public Transform[] blueSpawns;

    public Transform GetSpawnPoint(Selector_Equipos.Team team)
    {
        if (team == Selector_Equipos.Team.Rojo)
            return redSpawns[Random.Range(0, redSpawns.Length)];
        else
            return blueSpawns[Random.Range(0, blueSpawns.Length)];
    }
}
