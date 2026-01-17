using TMPro;
using UnityEngine;

namespace Starter
{
    /// <summary>
    /// Component that handles showing nicknames above player
    /// </summary>
    public class UINameplate : MonoBehaviour
    {
        public TextMeshProUGUI NicknameText;

        private Transform _cameraTransform;

        public void SetNickname(string nickname)
        {
            NicknameText.text = nickname;
        }

        // Nuevo método para cambiar el color según el equipo
        public void SetTeamColor(Color color)
        {
            if (NicknameText != null)
                NicknameText.color = color;
        }

        private void Awake()
        {
            _cameraTransform = Camera.main.transform;
            NicknameText.text = string.Empty;
        }

        private void LateUpdate()
        {
            // Rotate nameplate toward camera
            if (_cameraTransform != null)
                transform.rotation = _cameraTransform.rotation;
        }
        
        
    }
}