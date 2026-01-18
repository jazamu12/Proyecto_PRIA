using UnityEngine;

public class QuitGame : MonoBehaviour
{
    // Llamar este método desde un botón
    public void Quit()
    {
        Debug.Log("Cerrando el juego...");
        
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
    }
}