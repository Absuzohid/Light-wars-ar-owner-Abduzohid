using System;
using System.Collections.Generic;
using UnityEngine;

namespace LightWars.Networking
{
    [Serializable]
    public sealed class LobbyPlayer
    {
        public string Id;
        public string DisplayName;
        public bool IsHost;
        public bool IsReady;
        public int TeamIndex;
        public Color Color;
    }

    public sealed class LobbyManager : MonoBehaviour
    {
        [SerializeField] private int maxPlayers = 4;

        public bool IsHost { get; private set; }
        public string LobbyCode { get; private set; } = string.Empty;
        public IReadOnlyList<LobbyPlayer> Players => players;

        private readonly List<LobbyPlayer> players = new List<LobbyPlayer>();

        public event Action<LobbyPlayer> PlayerJoined;
        public event Action<string> PlayerLeft;

        public void HostLobby(string displayName)
        {
            IsHost = true;
            LobbyCode = LobbyCodeGenerator.Generate(6);
            players.Clear();
            AddPlayer(Guid.NewGuid().ToString("N"), displayName, true);
        }

        public bool JoinLobby(string code, string displayName)
        {
            if (string.IsNullOrWhiteSpace(code) || code.Length != 6)
            {
                return false;
            }

            IsHost = false;
            LobbyCode = code.Trim().ToUpperInvariant();
            players.Clear();
            AddPlayer(Guid.NewGuid().ToString("N"), displayName, false);
            return true;
        }

        private LobbyPlayer AddPlayer(string id, string name, bool isHost)
        {
            if (players.Count >= maxPlayers)
            {
                return null;
            }

            var player = new LobbyPlayer
            {
                Id = id,
                DisplayName = name,
                IsHost = isHost,
                IsReady = isHost,
                TeamIndex = players.Count % 2,
                Color = PlayerColor(players.Count)
            };
            players.Add(player);
            PlayerJoined?.Invoke(player);
            return player;
        }

        public bool AddRemotePlayer(string id, string displayName)
        {
            if (players.Count >= maxPlayers || FindById(id) != null)
            {
                return false;
            }

            AddPlayer(id, displayName, false);
            return true;
        }

        public LobbyPlayer FindById(string id)
        {
            for (var i = 0; i < players.Count; i++)
            {
                if (players[i].Id == id)
                {
                    return players[i];
                }
            }

            return null;
        }

        public void SetReady(string id, bool ready)
        {
            var player = FindById(id);
            if (player != null)
            {
                player.IsReady = ready;
            }
        }

        public void Leave(string id)
        {
            var player = FindById(id);
            if (player == null)
            {
                return;
            }

            players.Remove(player);
            PlayerLeft?.Invoke(id);
        }

        public bool EveryoneReady
        {
            get
            {
                if (players.Count < 2)
                {
                    return false;
                }

                for (var i = 0; i < players.Count; i++)
                {
                    if (!players[i].IsReady)
                    {
                        return false;
                    }
                }

                return true;
            }
        }

        public static Color PlayerColor(int index)
        {
            switch (index % 4)
            {
                case 0: return new Color(0.15f, 0.75f, 1f);
                case 1: return new Color(1f, 0.35f, 0.55f);
                case 2: return new Color(1f, 0.72f, 0.18f);
                default: return new Color(0.55f, 0.9f, 0.25f);
            }
        }
    }
}
