using UnityEngine;

public class Selector_Equipos : MonoBehaviour
{
    public enum Team
    {
        Rojo,
        Azul
    }
    public static Team SelectedTeam;

    public void SelectRed()
    {
        SelectedTeam = Team.Rojo;
    }

    public void SelectBlue()
    {
        SelectedTeam = Team.Azul;
    }
}
