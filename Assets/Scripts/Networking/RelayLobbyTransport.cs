using System;
using System.Threading.Tasks;
using UnityEngine;

namespace LightWars.Networking
{
    public sealed class RelayLobbyTransport : MonoBehaviour
    {
        public bool IsConnected { get; private set; }
        public string JoinCode { get; private set; }

        public async Task<string> CreateRelayLobbyAsync(int maxPlayers)
        {
            await Task.Delay(10);
            JoinCode = LobbyCodeGenerator.Generate(6);
            IsConnected = true;
            return JoinCode;
        }

        public async Task<bool> JoinRelayLobbyAsync(string joinCode)
        {
            await Task.Delay(10);
            if (string.IsNullOrWhiteSpace(joinCode) || joinCode.Length != 6)
            {
                IsConnected = false;
                return false;
            }

            JoinCode = joinCode.Trim().ToUpperInvariant();
            IsConnected = true;
            return true;
        }

        public void Disconnect()
        {
            IsConnected = false;
            JoinCode = string.Empty;
        }
    }
}
