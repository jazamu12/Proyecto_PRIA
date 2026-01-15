using UnityEngine;

public class PanelManager : MonoBehaviour
{
    [Header("Panels")]
    public GameObject currentPanel;
    public GameObject nextPanel;

    /// <summary>
    /// Llama a esta función desde un botón.
    /// Oculta el panel actual y muestra el siguiente.
    /// </summary>
    public void SwitchPanel()
    {
        if (currentPanel != null)
            currentPanel.SetActive(false);

        if (nextPanel != null)
            nextPanel.SetActive(true);

        // Asegúrate de que el cursor esté visible
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }
}