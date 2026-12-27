using LightSide;
using UnityEngine;

namespace UniTextExamples
{
    [System.Serializable]
    public sealed partial class OrbitLetters : GlyphParamModifier<float>
    {
        protected override string AttributeKey => "UniTextExamples.Orbit";
        protected override float ResolveParams(in RangeApplyContext context) => 76f;

        protected override void OnGlyph(UniTextMeshGenerator mesh, int cluster, in float height, float phase)
        {
            float delay = (cluster % 6) * 0.095f;
            float t = Mathf.Clamp01((phase - delay) / 1.65f);
            float jump = Mathf.Sin(t * Mathf.PI);
            var vertices = mesh.Vertices;
            int start = mesh.faceBaseIdx;
            var pivot = UniText.Glyph.Center(vertices, start);
            float size = 1f - 0.30f * jump;
            UniText.Glyph.Scale(vertices, start, pivot.x, pivot.y, size, size);
            float angle = Mathf.SmoothStep(0f, 2f * Mathf.PI, t);
            UniText.Glyph.Rotate(vertices, start, pivot.x, pivot.y, angle);
            mesh.OffsetQuad(start, 0, height * jump);
        }
    }

    public sealed class CustomTags : Panel
    {
        UniText label;
        OrbitLetters motion;
        float elapsed;
        bool active;

        void Start()
        {
            Begin("Custom C# tag", "STYLE", Rose);
            label = Label("", 170, 0, 30, 1140, Paper, true);
            label.Styles.Add(Style.Tag(new OrbitLetters { Clock = PlaybackClock.Manual }, "orbit"));
            label.Styles.Add(Style.Tag(new ColorModifier(), "mint", "#79F5D7"));
            label.Text = "MOTION";
            motion = label.GetModifier<OrbitLetters>();
            Label("Only the tagged glyphs follow the motion path.", 35, 0, -165, 1100, Muted);
            ActionButton("Apply tags", -165, 288, Run);
            ActionButton("Remove tags", 165, 288, () =>
            {
                active = false;
                label.Text = "MOTION";
            });
            Run();
        }

        void Run()
        {
            elapsed = 0;
            active = true;
            label.Text = "<mint><orbit>MOTION</orbit></mint>";
        }

        void Update()
        {
            if (!active) return;
            elapsed += Time.deltaTime;
            motion.Phase = Mathf.Repeat(elapsed, 3.6f);
        }
    }
}
