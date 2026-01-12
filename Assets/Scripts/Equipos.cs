using UnityEngine;
using UnityEngine.SceneManagement;

public class Equipos : MonoBehaviour
{
    public static Team SelectedTeam;

    public void SelectBlue()
    {
        SelectedTeam = Team.Blue;
        SceneManager.LoadScene("Main");
    }

    public void SelectRed()
    {   
        SelectedTeam = Team.Red;
        SceneManager.LoadScene("Main");
        
    }
}