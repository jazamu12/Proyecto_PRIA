using UnityEngine;
using Starter;

public class Equipos : MonoBehaviour
{
    public static Team SelectedTeam;
    public GameObject panelSeleccion;

    [Header("Referencia al UIGameMenu")]
    public UIGameMenu gameMenu;

    public void SelectBlue()
    {
        SelectedTeam = Team.Blue;
        Debug.Log("Equipo Azul seleccionado");

        if (gameMenu != null) gameMenu.StartGame();
        else Debug.LogError("No se ha asignado UIGameMenu en Equipos");

        if (panelSeleccion != null) panelSeleccion.SetActive(false);
        else Debug.LogError("No se ha asignado panelSeleccion en Equipos");
    }

    public void SelectRed()
    {
        SelectedTeam = Team.Red;
        Debug.Log("Equipo Rojo seleccionado");

        if (gameMenu != null) gameMenu.StartGame();
        else Debug.LogError("No se ha asignado UIGameMenu en Equipos");

        if (panelSeleccion != null) panelSeleccion.SetActive(false);
        else Debug.LogError("No se ha asignado panelSeleccion en Equipos");
    }
}