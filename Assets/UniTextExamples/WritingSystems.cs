using LightSide;
using UnityEngine;

namespace UniTextExamples
{
    public sealed class WritingSystems : Panel
    {
        UniText row;
        int index;
        readonly string[] lines = { "المرحلة 12  /  Level 12", "مرحبا، Unity!", "नमस्ते दुनिया", "こんにちは世界", "שלום, Unity!" };

        void Start()
        {
            Begin("Mixed scripts", "TYPESET", Lilac);
            Label("One label. Device font fallback.", 41, 0, 166, 1100, Muted, true);
            row = Label("", 76, 0, 21, 1060, Paper, system: true);
            row.Text = lines[0];
            Label("Arabic    Hindi    Japanese    Hebrew", 34, 0, -138, 1100, Lilac);
            ActionButton("Previous", -162, 285, () => Move(-1));
            ActionButton("Next", 162, 285, () => Move(1));
        }

        void Move(int delta)
        {
            index = (index + delta + lines.Length) % lines.Length;
            row.Text = lines[index];
        }
    }
}
