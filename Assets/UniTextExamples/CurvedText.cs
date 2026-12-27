using LightSide;
using UnityEngine;

namespace UniTextExamples
{
    public sealed class CurvedText : Panel
    {
        ArcModifier arc;
        bool moving = true;

        void Start()
        {
            Begin("Baseline curvature", "TYPESET", Lilac);
            var word = Label("", 160, 0, 35, 1110, Lime, true);
            var style = new ArcModifier();
            word.Styles.Add(Style.WholeText(style));
            word.Text = "ORBIT";
            arc = word.GetModifier<ArcModifier>();
            ActionButton("Bend up", -268, 242, () => SetAngle(-56));
            ActionButton("Animate", 0, 242, () => moving = true);
            ActionButton("Bend down", 268, 242, () => SetAngle(56));
        }

        void SetAngle(float angle) { moving = false; arc.Angle = angle; }

        void Update()
        {
            if (moving) arc.Angle = 56f * Mathf.Sin(Time.timeSinceLevelLoad * 1.8f);
        }
    }
}
