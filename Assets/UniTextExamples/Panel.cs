using LightSide;
using UnityEngine;
using UnityEngine.UI;

using UnityEngine.EventSystems;
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
using UnityEngine.InputSystem.UI;
#endif

namespace UniTextExamples
{
    // Shared scene presentation. Each example keeps its UniText code in a separate file.
    public abstract class Panel : MonoBehaviour
    {
        [SerializeField] Texture2D artwork;
        [SerializeField] TextAsset regular;
        [SerializeField] TextAsset bold;

        UniTextFont bodyFont;
        UniTextFont headingFont;
        Texture2D shade;
        protected static readonly Color Gold = new Color32(255, 215, 141, 255);
        protected static readonly Color Paper = new Color32(255, 247, 226, 255);
        protected static readonly Color Jade = new Color32(128, 253, 228, 255);
        protected static readonly Color Secondary = new Color32(210, 220, 237, 255);

        protected virtual bool ShadeFromBottom => false;

        protected static void EnsureInput()
        {
            if (EventSystem.current == null)
            {
                var es = new GameObject("Input", typeof(EventSystem));
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
                es.AddComponent<InputSystemUIInputModule>();
#else
                es.AddComponent<StandaloneInputModule>();
#endif
            }
        }

        protected virtual void Start()
        {
            var canvas = gameObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(960, 600);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
            gameObject.AddComponent<GraphicRaycaster>();
            bodyFont = UniTextFont.CreateFontAsset(regular.bytes);
            headingFont = UniTextFont.CreateFontAsset(bold.bytes);

            var sky = Box("Illustration", 0, 0, 960, 600, Color.white);
            sky.texture = artwork;
            var fit = sky.gameObject.AddComponent<AspectRatioFitter>();
            fit.aspectRatio = (float)artwork.width / artwork.height;
            fit.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
            var mask = Box("Contrast", 0, 0, 960, 600, Color.white);
            var rt = mask.rectTransform;
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.sizeDelta = Vector2.zero;
            shade = new Texture2D(256, 1, TextureFormat.RGBA32, false);
            shade.wrapMode = TextureWrapMode.Clamp;
            bool dialogue = ShadeFromBottom;
            for (int i = 0; i < 256; i++)
            {
                float f = Mathf.SmoothStep(1, 0, i / (dialogue ? 121f : 180f));
                shade.SetPixel(i, 0, new Color(0.016f, 0.039f, 0.105f, f * 0.94f));
            }
            shade.Apply();
            mask.texture = shade;
            if (dialogue)
            {
                rt.localRotation = Quaternion.Euler(0, 0, 90);
                rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
                rt.sizeDelta = new Vector2(600, 4000);
            }
        }

        protected RawImage Box(string name, float x, float y, float w, float h, Color color)
        {
            var node = new GameObject(name, typeof(RectTransform), typeof(RawImage));
            node.transform.SetParent(transform, false);
            var img = node.GetComponent<RawImage>();
            img.rectTransform.sizeDelta = new Vector2(w, h);
            img.rectTransform.anchoredPosition = new Vector2(x, y);
            img.color = color;
            img.raycastTarget = false;
            return img;
        }

        protected void Rule(float x, float y, float width)
        {
            Box("Rule", x + width / 2, y, width, 1, new Color(1f, 0.83f, 0.52f, 0.5f));
            Box("Inlay", x, y, 6, 6, Gold).transform.localRotation = Quaternion.Euler(0, 0, 45);
        }

        protected UniText Line(string value, float x, float y, int size, float width,
            Color color, bool heavy = false)
        {
            var node = new GameObject("Type", typeof(RectTransform));
            node.transform.SetParent(transform, false);
            var rect = (RectTransform)node.transform;
            rect.sizeDelta = new Vector2(width, size * 1.7f);
            rect.anchoredPosition = new Vector2(x + width * 0.5f, y);
            var label = node.AddComponent<UniText>();
            label.raycastTarget = false;
            label.Font = heavy ? headingFont : bodyFont;
            label.WordWrap = false;
            label.VerticalAlignment = VerticalAlignment.Middle;
            label.FontSize = size;
            label.color = color;
            label.Text = value;
            return label;
        }

        protected virtual void OnDestroy()
        {
            if (shade) Destroy(shade);
            if (bodyFont) Destroy(bodyFont);
            if (headingFont) Destroy(headingFont);
        }
    }
}
