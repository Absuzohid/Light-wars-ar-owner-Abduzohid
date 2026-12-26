using NUnit.Framework;
using LightWars.Networking;

namespace LightWars.Tests
{
    public sealed class LobbyTests
    {
        [Test]
        public void LobbyCodeHasSixCharacters()
        {
            var code = LobbyCodeGenerator.Generate();
            Assert.That(code.Length, Is.EqualTo(6));
        }

        [Test]
        public void LobbyCodeHasNoAmbiguousCharacters()
        {
            var code = LobbyCodeGenerator.Generate();
            Assert.That(code, Does.NotContain("0"));
            Assert.That(code, Does.NotContain("1"));
            Assert.That(code, Does.NotContain("I"));
            Assert.That(code, Does.NotContain("O"));
        }
    }
}
