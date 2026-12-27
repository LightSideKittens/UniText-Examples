using LightSide;
using UnityEngine;

namespace UniTextExamples
{
    public sealed class PaintLayers : Panel
    {
        UniText pop, status;
        int step;
        float elapsed;
        bool auto = true;

        void Start()
        {
            Begin("Paint layers", "STYLE", Rose);
            status = Label("", 38, 0, -171, 1100, Paper);
            ActionButton("Next layer", -173, 299, () => { auto = false; Advance(); });
            ActionButton("Auto play", 173, 299, () => { auto = true; elapsed = 0; });
            Advance();
        }

        void Update()
        {
            if (!auto) return;
            elapsed += Time.deltaTime;
            if (elapsed >= 1.15f) { elapsed = 0; Advance(); }
        }

        void Advance()
        {
            switch (step)
            {
                case 0:
                    if (pop) Destroy(pop.gameObject);
                    pop = Label("Pop!", 272, 0, 45, 1100, Hex("FFDD45"), true);
                    pop.transform.localRotation = Quaternion.Euler(0, 0, -6);
                    status.Text = "1 / 4    Fill";
                    break;
                case 1:
                    pop.Styles.Add(Style.WholeText(new StrokeModifier
                    { Paint = PaintRef.Solid((Color32)Rose), Width = UnitValue.Em(.075f) }));
                    status.Text = "2 / 4    Pink stroke";
                    break;
                case 2:
                    pop.Styles.Add(Style.WholeText(new StrokeModifier
                    { Paint = PaintRef.Solid((Color32)Paper), Width = UnitValue.Em(.028f) }));
                    status.Text = "3 / 4    Inner edge";
                    break;
                default:
                    pop.Styles.Add(Style.WholeText(new ShadowModifier
                    { Paint = PaintRef.Solid((Color32)Lilac), Blur = UnitValue.Em(.01f), Spread = UnitValue.Em(.065f) }));
                    status.Text = "4 / 4    Shadow";
                    break;
            }
            step = (step + 1) % 4;
        }
    }
}
