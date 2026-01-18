using UnityEngine;
using TMPro;
using Starter;
using Starter.Shooter;

public class Equipos : MonoBehaviour
{
    public static Team SelectedTeam;
    
    [Header("Paneles")]
    public GameObject panelSeleccion;
    public GameObject panelEquipoLleno;
    
    [Header("Texto del panel de equipo lleno")]
    public TextMeshProUGUI textoEquipoLleno;
    
    [Header("Referencia al UIGameMenu")]
    public UIGameMenu gameMenu;

    private void Start()
    {
        // Asegurarse de que el panel de equipo lleno esté oculto al inicio
        if (panelEquipoLleno != null)
        {
            panelEquipoLleno.SetActive(false);
        }
    }

    public void SelectBlue()
    {
        SelectedTeam = Team.Blue;
        Debug.Log("Equipo Azul seleccionado");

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

        if (gameMenu != null) 
            gameMenu.StartGame();
        else 
            Debug.LogError("No se ha asignado UIGameMenu en Equipos");

        if (panelSeleccion != null) 
            panelSeleccion.SetActive(false);
        else 
            Debug.LogError("No se ha asignado panelSeleccion en Equipos");
    }

    public void ShowTeamFullPanel(Team team)
    {
        if (panelEquipoLleno != null)
        {
            panelEquipoLleno.SetActive(true);
            
            if (textoEquipoLleno != null)
            {
                textoEquipoLleno.text = $"EQUIPO {team.ToString().ToUpper()} LLENO\n(3/3 jugadores)";
            }
        }
        else
        {
            Debug.LogError("No se ha asignado panelEquipoLleno en Equipos");
        }
    }

    public void BackToMenu()
    {
        if (gameMenu != null)
        {
            gameMenu.BackToMenu();
        }
        else
        {
            Debug.LogError("No se ha asignado UIGameMenu en Equipos");
        }
    }
}