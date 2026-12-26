using LightWars.Core;
using LightWars.Networking;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace LightWars.UI
{
    public sealed class GameMenuController : MonoBehaviour
    {
        private LobbyManager lobby;
        private Canvas canvas;
        private TMP_InputField codeInput;
        private TMP_Text codeText;
        private TMP_Text statusText;
        private GameMode selectedMode = GameMode.SoloAR;
        private RelayLobbyTransport relayTransport;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Create()
        {
            if (Object.FindObjectOfType<GameMenuController>() != null)
            {
                return;
            }

            var menu = new GameObject("LightWarsMenu");
            menu.AddComponent<GameMenuController>();
            menu.AddComponent<LobbyManager>();
        }

        private void Awake()
        {
            lobby = GetComponent<LobbyManager>();
            relayTransport = gameObject.GetComponent<RelayLobbyTransport>();
            if (relayTransport == null)
            {
                relayTransport = gameObject.AddComponent<RelayLobbyTransport>();
            }
            BuildMenu();
        }

        private void BuildMenu()
        {
            var canvasObject = new GameObject("GameMenuCanvas");
            canvasObject.transform.SetParent(transform, false);
            canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 100;
            canvasObject.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            canvasObject.GetComponent<CanvasScaler>().referenceResolution = new Vector2(1080f, 1920f);
            canvasObject.AddComponent<GraphicRaycaster>();

            var panel = CreatePanel(canvasObject.transform);
            CreateTitle(panel.transform, "LIGHT WARS AR");
            CreateText(panel.transform, "Rejimni tanlang", 72f, new Vector2(0f, 640f));

            CreateButton(panel.transform, "SOLO AR", new Vector2(0f, 430f), () => SetMode(GameMode.SoloAR));
            CreateButton(panel.transform, "DO'STLAR JANGI", new Vector2(0f, 280f), () => SetMode(GameMode.FriendlyLobby));
            CreateButton(panel.transform, "JAMOAVIY O'YIN", new Vector2(0f, 130f), () => SetMode(GameMode.TeamBattle));

            var codeLabel = CreateText(panel.transform, "Lobby kodi", 48f, new Vector2(0f, -80f));
            codeInput = CreateInput(panel.transform, new Vector2(0f, -190f));
            codeText = CreateText(panel.transform, "", 52f, new Vector2(0f, -320f));
            statusText = CreateText(panel.transform, "2-4 o'yinchi", 42f, new Vector2(0f, -440f));

            CreateButton(panel.transform, "XONA YARATISH", new Vector2(-210f, -610f), HostLobby);
            CreateButton(panel.transform, "ULANISH", new Vector2(210f, -610f), JoinLobby);
        }

        private RectTransform CreatePanel(Transform parent)
        {
            var panelObject = new GameObject("Panel");
            panelObject.transform.SetParent(parent, false);
            var rect = panelObject.AddComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            var image = panelObject.AddComponent<Image>();
            image.color = new Color(0.02f, 0.06f, 0.12f, 0.96f);
            return rect;
        }

        private TMP_Text CreateTitle(Transform parent, string text)
        {
            var title = CreateText(parent, text, 82f, new Vector2(0f, 820f));
            title.color = new Color(0.2f, 0.85f, 1f);
            title.fontStyle = FontStyles.Bold;
            return title;
        }

        private TMP_Text CreateText(Transform parent, string text, float size, Vector2 position)
        {
            var objectText = new GameObject("Text");
            objectText.transform.SetParent(parent, false);
            var rect = objectText.AddComponent<RectTransform>();
            rect.sizeDelta = new Vector2(950f, 100f);
            rect.anchoredPosition = position;

            var tmp = objectText.AddComponent<TextMeshProUGUI>();
            tmp.text = text;
            tmp.fontSize = size;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.color = Color.white;
            tmp.enableAutoSizing = false;
            return tmp;
        }

        private TMP_InputField CreateInput(Transform parent, Vector2 position)
        {
            var inputObject = new GameObject("LobbyCodeInput");
            inputObject.transform.SetParent(parent, false);
            var rect = inputObject.AddComponent<RectTransform>();
            rect.sizeDelta = new Vector2(650f, 110f);
            rect.anchoredPosition = position;
            var image = inputObject.AddComponent<Image>();
            image.color = new Color(0.08f, 0.16f, 0.24f);
            var input = inputObject.AddComponent<TMP_InputField>();

            var textObject = new GameObject("Text");
            textObject.transform.SetParent(inputObject.transform, false);
            var textRect = textObject.AddComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = new Vector2(20f, 10f);
            textRect.offsetMax = new Vector2(-20f, -10f);
            var text = textObject.AddComponent<TextMeshProUGUI>();
            text.fontSize = 54f;
            text.alignment = TextAlignmentOptions.Center;
            text.color = Color.white;
            input.textComponent = text;

            var placeholderObject = new GameObject("Placeholder");
            placeholderObject.transform.SetParent(inputObject.transform, false);
            var placeholderRect = placeholderObject.AddComponent<RectTransform>();
            placeholderRect.anchorMin = Vector2.zero;
            placeholderRect.anchorMax = Vector2.one;
            placeholderRect.offsetMin = new Vector2(20f, 10f);
            placeholderRect.offsetMax = new Vector2(-20f, -10f);
            var placeholder = placeholderObject.AddComponent<TextMeshProUGUI>();
            placeholder.text = "ABC123";
            placeholder.fontSize = 54f;
            placeholder.alignment = TextAlignmentOptions.Center;
            placeholder.color = new Color(0.7f, 0.8f, 0.9f);
            input.placeholder = placeholder;
            input.characterLimit = 6;
            input.characterValidation = TMP_InputField.CharacterValidation.Alphanumeric;
            return input;
        }

        private void CreateButton(Transform parent, string label, Vector2 position, UnityEngine.Events.UnityAction action)
        {
            var buttonObject = new GameObject(label);
            buttonObject.transform.SetParent(parent, false);
            var rect = buttonObject.AddComponent<RectTransform>();
            rect.sizeDelta = new Vector2(720f, 120f);
            rect.anchoredPosition = position;

            var image = buttonObject.AddComponent<Image>();
            image.color = new Color(0.08f, 0.48f, 0.78f);
            var button = buttonObject.AddComponent<Button>();
            button.targetGraphic = image;
            button.onClick.AddListener(action);

            var textObject = new GameObject("Label");
            textObject.transform.SetParent(buttonObject.transform, false);
            var textRect = textObject.AddComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = Vector2.zero;
            textRect.offsetMax = Vector2.zero;
            var text = textObject.AddComponent<TextMeshProUGUI>();
            text.text = label;
            text.fontSize = 48f;
            text.alignment = TextAlignmentOptions.Center;
            text.fontStyle = FontStyles.Bold;
            text.color = Color.white;
        }

        private void SetMode(GameMode mode)
        {
            selectedMode = mode;
            statusText.text = MatchModes.GetTitle(mode);
        }

        private void HostLobby()
        {
            lobby.HostLobby("Host");
            codeText.text = "KOD: " + lobby.LobbyCode;
            statusText.text = "1/" + MatchModes.GetRecommendedMaxPlayers(selectedMode) + " — ulanishga tayyor";
        }

        private void JoinLobby()
        {
            if (lobby.JoinLobby(codeInput.text, "Player"))
            {
                codeText.text = "KOD: " + lobby.LobbyCode;
                statusText.text = "Xonaga ulandi";
            }
            else
            {
                statusText.text = "Kod 6 belgidan iborat bo'lishi kerak";
            }
        }
    }
}
