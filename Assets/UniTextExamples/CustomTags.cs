using LightSide;
using UnityEngine;

namespace UniTextExamples
{
    [System.Serializable]
    public sealed partial class Bounce : GlyphParamModifier<float>
    {
        protected override string AttributeKey => "UniTextExamples.Bounce";
        protected override float ResolveParams(in RangeApplyContext context) => 6f;

        protected override void OnGlyph(UniTextMeshGenerator mesh, int cluster,
            in float height, float phase)
        {
            float rise = Mathf.Abs(Mathf.Sin(phase * 4f - cluster * 0.42f));
            mesh.OffsetQuad(mesh.faceBaseIdx, 0f, height * rise);
        }
    }

    public sealed class CustomTags : Panel
    {
        protected override void Start()
        {
            base.Start();
            Line("L E G E N D A R Y     /     B O W", -405, 174, 14, 390, Gold, true);
            Line("Galeheart", -410, 106, 65, 440, Paper, true);
            Rule(-402, 48, 332);
            Line("124", -407, -12, 42, 105, Paper, true);
            Line("Attack", -311, -17, 20, 140, Secondary);
            Line("+18%", -405, -67, 28, 100, Jade, true);
            Line("Critical chance", -311, -68, 21, 270, Secondary);

            var effect = Line("", -405, -148, 25, 450, Paper);
            effect.Styles.Add(Style.Tag(new Bounce(), "gust"));
            effect.Styles.Add(Style.Tag(new ColorModifier(), "jade", "#80FDE4"));
            effect.Text = "Every third hit calls a <jade><gust>gale</gust></jade>.";
            Line("Forged at the Shrine of Winds", -405, -203, 17, 430, Secondary);
        }
    }
}
