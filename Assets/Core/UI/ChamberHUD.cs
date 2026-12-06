using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace TheOneFramework.UI
{
    // In-game HUD: shows which test chamber you're in and a progress bar towards the end of the course.
    // Makes itself on game start (nothing to put in a scene) and only shows in the chamber levels.
    // Resolution independent: Canvas Scaler (1920x1080 reference) + top-left anchors.
    public class ChamberHUD : MonoBehaviour
    {
        private const int FirstChamberLevel = 1;
        private const int LastChamberLevel = 6;

        private static ChamberHUD instance;

        private GameObject root;
        private TextMeshProUGUI chamberText;
        private TextMeshProUGUI subText;
        private Slider progress;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            instance = null;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Bootstrap()
        {
            if (instance != null) return;
            var go = new GameObject("ChamberHUD");
            DontDestroyOnLoad(go);
            instance = go.AddComponent<ChamberHUD>();
        }

        private void Awake()
        {
            Build();
            SceneManager.sceneLoaded += OnSceneLoaded;
            Refresh(SceneManager.GetActiveScene());
        }

        private void OnDestroy()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode) => Refresh(SceneManager.GetActiveScene());

        private void Update()
        {
            // LevelManager can preload + activate the next level; follow whatever scene is active.
            if (Time.frameCount % 30 == 0) Refresh(SceneManager.GetActiveScene());
        }

        // Goal + (new) controls per level. Index = level number. Levels 7 and 8 (the twist and the
        // ending) have no HUD on purpose: the test is over, the player is on their own.
        private static readonly string[] Goals =
        {
            "Find the lift down into the facility",          // 0 surface
            "Pick up the portal device and reach the exit",  // 1
            "Put a cube on the button to open the exit",     // 2
            "Get the cube past the emancipation grid",       // 3
            "Fold out the bridge to reach the exit",         // 4
            "Use momentum to cross the gap",                 // 5
            "Two cubes, two plates. Mind the timer",         // 6
        };

        private static readonly string[] Hints =
        {
            "WASD walk  ·  Space jump  ·  Shift run  ·  V camera",
            "Left click blue portal  ·  Right click orange portal",
            "F pick up / drop  ·  Left click while holding: throw",
            "The grid erases portals and whatever you carry",
            "Look around: not every wall is what it seems",
            "Speedy thing goes in, speedy thing comes out",
            "The timer button gives you 7 seconds",
        };

        private void Refresh(Scene scene)
        {
            int level = ParseLevel(scene.name);
            bool show = level >= 0 && level < Goals.Length;
            root.SetActive(show);
            if (!show) return;

            bool inChamber = level >= FirstChamberLevel && level <= LastChamberLevel;
            int total = LastChamberLevel - FirstChamberLevel + 1;
            int current = level - FirstChamberLevel + 1;

            chamberText.text = inChamber
                ? $"TEST CHAMBER {current:00} <size=60%><alpha=#88>/ {total:00}</size>"
                : "SURFACE";
            subText.text = $"<b>Goal:</b> {Goals[level]}\n<size=85%><alpha=#99>{Hints[level]}</size>";
            progress.gameObject.SetActive(inChamber);
            if (inChamber) progress.value = (float)current / total;
        }

        private static int ParseLevel(string sceneName)
        {
            if (!sceneName.StartsWith("Level_")) return -1;
            return int.TryParse(sceneName.Substring(6), out int n) ? n : -1;
        }

        private void Build()
        {
            Canvas canvas = gameObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 50;

            CanvasScaler scaler = gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;

            // Panel anchored to the top-left corner.
            root = new GameObject("Panel", typeof(RectTransform));
            root.transform.SetParent(transform, false);
            var panel = (RectTransform)root.transform;
            panel.anchorMin = panel.anchorMax = panel.pivot = new Vector2(0, 1);
            panel.anchoredPosition = new Vector2(40, -36);
            panel.sizeDelta = new Vector2(520, 150);

            var bg = root.AddComponent<Image>();
            bg.color = new Color(0.05f, 0.07f, 0.09f, 0.55f);
            bg.raycastTarget = false;

            chamberText = MakeText("Chamber", panel, new Vector2(20, -12), 34, FontStyles.Bold, Color.white);
            subText = MakeText("GoalAndHint", panel, new Vector2(20, -58), 20, FontStyles.Normal, new Color(0.75f, 0.85f, 0.95f));
            subText.rectTransform.sizeDelta = new Vector2(-40, 60);

            progress = MakeBar(panel);
        }

        private static TextMeshProUGUI MakeText(string name, RectTransform parent, Vector2 pos, float size, FontStyles style, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = new Vector2(0, 1);
            rt.anchorMax = new Vector2(1, 1);
            rt.pivot = new Vector2(0, 1);
            rt.anchoredPosition = pos;
            rt.sizeDelta = new Vector2(-40, size * 1.3f);

            var text = go.AddComponent<TextMeshProUGUI>();
            text.fontSize = size;
            text.fontStyle = style;
            text.color = color;
            text.textWrappingMode = TextWrappingModes.NoWrap;
            text.raycastTarget = false;
            return text;
        }

        private static Slider MakeBar(RectTransform parent)
        {
            var go = new GameObject("Progress", typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = new Vector2(0, 0);
            rt.anchorMax = new Vector2(1, 0);
            rt.pivot = new Vector2(0.5f, 0);
            rt.anchoredPosition = new Vector2(0, 16);
            rt.sizeDelta = new Vector2(-40, 8);

            var back = go.AddComponent<Image>();
            back.color = new Color(1, 1, 1, 0.15f);
            back.raycastTarget = false;

            var fillArea = new GameObject("Fill Area", typeof(RectTransform));
            fillArea.transform.SetParent(go.transform, false);
            var fa = (RectTransform)fillArea.transform;
            fa.anchorMin = Vector2.zero;
            fa.anchorMax = Vector2.one;
            fa.offsetMin = fa.offsetMax = Vector2.zero;

            var fill = new GameObject("Fill", typeof(RectTransform));
            fill.transform.SetParent(fillArea.transform, false);
            var fr = (RectTransform)fill.transform;
            fr.anchorMin = Vector2.zero;
            fr.anchorMax = Vector2.one;
            fr.offsetMin = fr.offsetMax = Vector2.zero;
            var fillImage = fill.AddComponent<Image>();
            fillImage.color = new Color(1.0f, 0.6f, 0.15f); // Portal orange
            fillImage.raycastTarget = false;

            var slider = go.AddComponent<Slider>();
            slider.fillRect = fr;
            slider.interactable = false;
            slider.transition = Selectable.Transition.None;
            slider.minValue = 0;
            slider.maxValue = 1;
            return slider;
        }
    }
}
