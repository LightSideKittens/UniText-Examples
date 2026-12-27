using LightSide;
using UnityEngine;
using UnityEngine.UI;

namespace UniTextExamples
{
    [System.Serializable]
    public sealed partial class Bounce : GlyphParamModifier<float>
    {
        protected override string AttributeKey => "UniTextExamples.Bounce";
        protected override float ResolveParams(in RangeApplyContext context) => 12f;

        protected override void OnGlyph(UniTextMeshGenerator mesh, int cluster,
            in float height, float phase)
        {
            // Alternate the two sets of clusters. Each pair shares a baseline between jumps.
            float beat = Mathf.Sin(phase * Mathf.PI * 2f);
            float rise = Mathf.Max(0f, (cluster & 1) == 0 ? beat : -beat);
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

            var effect = Line("", -405, -150, 31, 460, Paper, true);
            effect.Styles.Add(Style.Tag(new Bounce(), "gust"));
            effect.Styles.Add(Style.Tag(new ColorModifier(), "jade", "#80FDE4"));
            EnsureInput();
            var background = Box("Toggle tags", -316, -221, 178, 46, Gold);
            background.raycastTarget = true;
            var button = background.gameObject.AddComponent<Button>();
            button.targetGraphic = background;
            var action = Line("", -383, -221, 20, 160, Color.black, true);
            bool styled = false;

            void Show(bool enabled)
            {
                styled = enabled;
                effect.Text = enabled ? "Cast <jade><gust>Gale Surge</gust></jade>" : "Cast Gale Surge";
                action.Text = enabled ? "Remove tags" : "Apply tags";
            }

            button.onClick.AddListener(() => Show(!styled));
            Show(false);
        }
    }
}
