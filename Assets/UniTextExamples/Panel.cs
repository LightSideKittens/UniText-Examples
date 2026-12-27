using LightSide;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using UnityEngine.EventSystems;
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
using UnityEngine.InputSystem.UI;
#endif

namespace UniTextExamples
{
    // Shared presentation only. The example scripts own their text, behaviors and commands.
    public abstract class Panel : MonoBehaviour
    {
        [SerializeField] TextAsset regular;
        [SerializeField] TextAsset bold;
        [SerializeField] Texture2D wordmark;
        protected UniTextFont Body, Display;
        protected static readonly Color Ink = Hex("110E1C"), Paper = Hex("FFF9EC"),
            Mint = Hex("79F5D7"), Lime = Hex("DEFD61"), Rose = Hex("FF598A"),
            Gold = Hex("FFBE69"), Lilac = Hex("B9A4FF"), Muted = Hex("CEC7DC"), Slate = Hex("282239");
        protected static Color Hex(string value)
        {
            ColorUtility.TryParseHtmlString("#" + value, out var color);
            return color;
        }

        static void EnsureInput()
        {
            if (EventSystem.current != null) return;
            var input = new GameObject("Input", typeof(EventSystem));
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
            input.AddComponent<InputSystemUIInputModule>();
#else
            input.AddComponent<StandaloneInputModule>();
#endif
        }

        protected void Begin(string section, string title, Color accent, bool background = true)
        {
            EnsureInput();
            var canvas = gameObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1200, 720);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
            gameObject.AddComponent<GraphicRaycaster>();
            Body = UniTextFont.CreateFontAsset(regular.bytes);
            Display = UniTextFont.CreateFontAsset(bold.bytes);
            if (background) Surface("Background", 0, 0, 6400, 6400, Ink, 0);
            Picture("UniText", wordmark, -455, 283, 184, 65);
            Label(section, 26, 215, 283, 310, Muted);
            Surface("Number", 462, 283, 166, 53, accent, 26);
            Label(title, 27, 462, 283, 165, Ink, true);
        }

        protected RectTransform Node(string name, float x, float y, float width, float height)
        {
            var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            rect.SetParent(transform, false);
            rect.gameObject.layer = gameObject.layer;
            rect.sizeDelta = new Vector2(width, height);
            rect.anchoredPosition = new Vector2(x, y);
            return rect;
        }

        protected RectTransform Surface(string name, float x, float y, float width, float height,
            Color color, float radius = 20)
        {
#if UNITEXT_EXAMPLES_UNIGUI
            var shape = UniGUI.Shape(transform, ShapeKind.RoundedRect, radius, name);
            shape.Layer<FillLayer>().Paint = ShapePaint.Solid(color);
            var rect = shape.RectTransform;
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(.5f, .5f);
            rect.sizeDelta = new Vector2(width, height);
            rect.anchoredPosition = new Vector2(x, y);
#else
            var rect = Node(name, x, y, width, height);
            var image = rect.gameObject.AddComponent<Image>();
            image.color = color;
            image.raycastTarget = false;
#endif
            return rect;
        }

        protected void Picture(string name, Texture source, float x, float y, float w, float h)
        {
            var rect = Node(name, x, y, w, h);
#if UNITEXT_EXAMPLES_UNIGUI
            var image = rect.gameObject.AddComponent<UniImage>();
            image.Texture = source;
            image.RaycastTarget = false;
#else
            var image = rect.gameObject.AddComponent<RawImage>();
            image.texture = source;
            image.raycastTarget = false;
#endif
        }

        protected UniText Label(string value, float size, float x, float y, float width,
            Color color, bool bold = false, bool system = false)
        {
            var rect = Node("Label", x, y, width, size * 1.65f);
            var label = rect.gameObject.AddComponent<UniText>();
            label.raycastTarget = false;
            if (!system) label.Font = bold ? Display : Body;
            label.FontSize = size;
            label.HorizontalAlignment = HorizontalAlignment.Center;
            label.VerticalAlignment = VerticalAlignment.Middle;
            label.WordWrap = false;
            label.color = color;
            label.Text = value;
            return label;
        }

        protected UniText ActionButton(string name, float x, float width, UnityAction click)
        {
            Surface(name + " surface", x, -273, width, 68, Paper, 34);
            var node = Node(name, x, -273, width, 68);
            var hit = node.gameObject.AddComponent<Image>();
            hit.color = Color.clear;
            var button = node.gameObject.AddComponent<Button>();
            button.targetGraphic = hit;
            button.onClick.AddListener(click);
            return Label(name, 27, x, -273, width, Ink, true);
        }

        protected static Camera StageCamera()
        {
            var camera = new GameObject("Stage camera").AddComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = Ink;
            camera.transform.position = new Vector3(0, 0, -13);
            camera.fieldOfView = 32;
            return camera;
        }

        protected static Material FlatMaterial(Color color)
        {
            var shader = Shader.Find("Universal Render Pipeline/Unlit") ?? Shader.Find("Unlit/Color");
            if (UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline == null)
                shader = Shader.Find("Unlit/Color");
            var material = new Material(shader);
            material.color = color;
            if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", color);
            return material;
        }

        protected virtual void OnDestroy()
        {
            if (Body) Destroy(Body);
            if (Display) Destroy(Display);
        }
    }
}
