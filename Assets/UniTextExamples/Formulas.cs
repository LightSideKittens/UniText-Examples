using LightSide;
using UnityEngine;

namespace UniTextExamples
{
    public sealed class Formulas : Panel
    {
        [SerializeField] TextAsset mathFont;
        UniTextFont math;
        UniText label, source;

        void Start()
        {
            Begin("OpenType MATH", "TYPESET", Lilac);
            math = UniTextFont.CreateFontAsset(mathFont.bytes);
            label = Label("", 94, 0, 41, 1120, Paper);
            label.Styles.Add(Style.FromSource(new MathParseRule { Delimiters = MathDelimiters.LatexInline },
                new MathModifier { MathFont = math, Mode = MathMode.Display }));
            source = Label("", 32, 0, -169, 1120, Lilac);
            ActionButton("Integral", -298, 264, () => Show(@"$\int_0^1 x^2\,dx=\frac{1}{3}$"));
            ActionButton("Sum", 0, 264, () => Show(@"$\sum_{k=1}^{n} k=\frac{n(n+1)}{2}$"));
            ActionButton("Chemistry", 298, 264, () => Show(@"$\ce{2H2 + O2 -> 2H2O}$"));
            Show(@"$\int_0^1 x^2\,dx=\frac{1}{3}$");
        }

        void Show(string value) { source.Text = value; label.Text = value; }

        protected override void OnDestroy()
        {
            if (math) Destroy(math);
            base.OnDestroy();
        }
    }
}
