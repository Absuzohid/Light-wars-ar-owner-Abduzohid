using TMPro;
using UnityEngine;

namespace LightWars.Networking
{
    public sealed class PlayerIdentity : MonoBehaviour
    {
        [SerializeField] private string playerName = "Player";
        [SerializeField] private Color playerColor = Color.cyan;

        private Transform labelTarget;

        public void Configure(string name, Color color)
        {
            playerName = name;
            playerColor = color;

            var canvasObject = new GameObject("PlayerLabel");
            canvasObject.transform.SetParent(transform, false);
            canvasObject.transform.localPosition = new Vector3(0f, 1.05f, 0f);

            var canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            canvas.worldCamera = Camera.main;
            canvasObject.AddComponent<UnityEngine.UI.CanvasScaler>();
            canvasObject.transform.localScale = Vector3.one * 0.0015f;

            var textObject = new GameObject("PLAYER");
            textObject.transform.SetParent(canvasObject.transform, false);
            var text = textObject.AddComponent<TextMeshProUGUI>();
            text.text = "PLAYER  " + playerName.ToUpperInvariant();
            text.fontSize = 42;
            text.color = playerColor;
            text.alignment = TextAlignmentOptions.Center;
            text.enableWordWrapping = false;
            var rect = text.rectTransform;
            rect.sizeDelta = new Vector2(700f, 90f);
            rect.anchoredPosition = Vector2.zero;

            labelTarget = canvasObject.transform;
        }

        private void Update()
        {
            if (labelTarget != null && Camera.main != null)
            {
                labelTarget.rotation = Quaternion.LookRotation(
                    labelTarget.position - Camera.main.transform.position,
                    Vector3.up);
            }
        }
    }
}
