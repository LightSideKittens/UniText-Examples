using LightSide;
using UnityEngine;

namespace UniTextExamples
{
    public sealed class SolidText : Panel
    {
#if UNITEXT_3D
        UniText3D title;
        Material face, sides;
#endif

        void Start()
        {
            gameObject.layer = 5; // UI
            Begin("Runtime extrusion", "3D", Gold, false);
            // Keep the 3D preview isolated from other world renderers during scene changes.
            const int stage = 2; // Built-in Ignore Raycast layer
            var camera = StageCamera();
            camera.cullingMask = (1 << stage) | (1 << 5);

#if UNITEXT_3D
            var go = new GameObject("Solid", typeof(RectTransform));
            go.layer = stage;
            var rect = (RectTransform)go.transform;
            rect.sizeDelta = new Vector2(1280, 360);
            rect.localScale = Vector3.one * 0.01f;
            title = go.AddComponent<UniText3D>();
            title.Font = Display;
            title.FontSize = 260;
            title.HorizontalAlignment = HorizontalAlignment.Center;
            title.VerticalAlignment = VerticalAlignment.Middle;
            title.Text = "TYPE";
            title.Depth = .32f;
            face = FlatMaterial(Lime);
            sides = FlatMaterial(Hex("8050FF"));
            title.FaceMaterial = face;
            title.SideMaterial = sides;
            ActionButton("Flat", -262, 232, () => title.Depth = .01f);
            ActionButton("Extrude", 0, 232, () => title.Depth = .45f);
            ActionButton("Change text", 277, 262, () => title.Text = title.Text == "TYPE" ? "LIVE" : "TYPE");
#else
            Label("Enable the UniText 3D module", 55, 0, 35, 1100, Lime, true);
            Label("Project Settings  /  LightSide  /  UniText  /  Modules", 32, 0, -69, 1100, Paper);
#endif
        }

#if UNITEXT_3D
        void Update()
        {
            title.transform.localRotation = Quaternion.Euler(12, 38 * Mathf.Sin(Time.timeSinceLevelLoad * 1.6f), -6);
        }

        protected override void OnDestroy()
        {
            if (title) Destroy(title.gameObject);
            if (face) Destroy(face);
            if (sides) Destroy(sides);
            base.OnDestroy();
        }
#endif
    }
}
