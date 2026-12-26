using System;
using System.Text;

namespace LightWars.Networking
{
    public static class LobbyCodeGenerator
    {
        private const string Alphabet = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";

        public static string Generate(int length = 6)
        {
            if (length <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(length));
            }

            var random = new Random();
            var code = new StringBuilder(length);
            for (var i = 0; i < length; i++)
            {
                code.Append(Alphabet[random.Next(Alphabet.Length)]);
            }

            return code.ToString();
        }
    }
}

