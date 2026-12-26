using UnityEngine;

namespace LightWars.UI
{
    public sealed class LobbyView : MonoBehaviour
    {
        [SerializeField] private TMPro.TMP_Text lobbyCodeText;
        [SerializeField] private TMPro.TMP_InputField lobbyCodeInput;

        public void ShowLobbyCode(string code)
        {
            if (lobbyCodeText != null)
            {
                lobbyCodeText.text = code;
            }
        }

        public string ReadLobbyCode()
        {
            return lobbyCodeInput == null
                ? string.Empty
                : lobbyCodeInput.text.Trim().ToUpperInvariant();
        }
    }
}
