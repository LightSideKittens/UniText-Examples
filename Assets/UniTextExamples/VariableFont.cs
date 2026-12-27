using LightSide;
using UnityEngine;

namespace UniTextExamples
{
    public sealed class VariableFont : Panel
    {
        [SerializeField] TextAsset variable;
        UniTextFont face;
        UniText sample, readout;
        RectTransform handle;
        bool auto = true;
        int previous;

        void Start()
        {
            Begin("Variable font", "STYLE", Rose);
            face = UniTextFont.CreateFontAsset(variable.bytes);
            sample = Label("", 202, 0, 77, 1120, Lime);
            sample.Font = face;
            sample.Styles.Add(Style.Tag(new VariationModifier(), "var"));
            Surface("Weight track", 0, -83, 844, 10, Slate, 5);
            handle = Surface("Weight", 0, -83, 32, 32, Lime, 16);
            readout = Label("", 37, 0, -157, 1000, Paper);
            ActionButton("Light", -265, 235, () => SetWeight(200));
            ActionButton("Animate", 0, 235, () => auto = true);
            ActionButton("Black", 265, 235, () => SetWeight(900));
        }

        void Update()
        {
            if (auto) Show(Mathf.RoundToInt(500 - 400 * Mathf.Cos(Time.timeSinceLevelLoad * 1.65f)));
        }

        void SetWeight(int weight) { auto = false; Show(weight); }

        void Show(int weight)
        {
            if (previous == weight) return;
            previous = weight;
            sample.Text = $"<var={weight}>Outfit</var>";
            handle.anchoredPosition = new Vector2(weight - 500, -83);
            readout.Text = $"wght   {weight}     /     one font file";
        }

        protected override void OnDestroy()
        {
            if (face) Destroy(face);
            base.OnDestroy();
        }
    }
}
