using UnityEngine;
using Starter; // Asegúrate que este es el namespace donde está UIGameMenu

public class Equipos : MonoBehaviour
{
    public static Team SelectedTeam;
    public GameObject panelSeleccion; // Arrastra aquí tu panel desde el inspector

    [Header("Referencia al UIGameMenu")]
    public UIGameMenu gameMenu; // Arrastra el objeto con UIGameMenu en el Inspector

    public void SelectBlue()
    {
        SelectedTeam = Team.Blue;
        Debug.Log("Equipo Azul seleccionado");

        // Llamar a StartGame del UIGameMenu
        if (gameMenu != null)
            gameMenu.StartGame();
        else
            Debug.LogError("No se ha asignado UIGameMenu en Equipos");
        if (panelSeleccion != null)
            panelSeleccion.SetActive(false);
        else
            Debug.LogError("No se ha asignado panelSeleccion en Equipos");
    }

    public void SelectRed()
    {
        SelectedTeam = Team.Red;
        Debug.Log("Equipo Rojo seleccionado");

        // Llamar a StartGame del UIGameMenu
        if (gameMenu != null)
            gameMenu.StartGame();
        else
            Debug.LogError("No se ha asignado UIGameMenu en Equipos");
        if (panelSeleccion != null)
            panelSeleccion.SetActive(false);
        else
            Debug.LogError("No se ha asignado panelSeleccion en Equipos");
    }
}