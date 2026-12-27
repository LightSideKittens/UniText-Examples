using LightSide;
using UnityEngine;

namespace UniTextExamples
{
    public sealed class EmojiEditing : Panel
    {
        readonly string[] icons = { "👩🏽‍🚀", "🌍", "🦄", "👨‍👩‍👧‍👦" };
        UniTextEditable field;
        UniText count;

        void Start()
        {
            Begin("One key per cluster", "TYPESET", Lilac);
            Surface("Field", 0, 60, 1040, 258, Slate);
            var text = Label("", 160, 0, 60, 1020, Paper, system: true);
            text.gameObject.AddComponent<UniTextSelectable>();
            field = text.gameObject.AddComponent<UniTextEditable>();
            field.Behaviors.Add(new LengthLimitBehavior { Limit = 4 });
            count = Label("", 38, 0, -149, 1030, Lime, true);
            field.ValueChanged += value => count.Text = $"UTF-16 units remaining    {value.Length}";
            ActionButton("Backspace", -158, 280, () => field.DeletePrevious());
            ActionButton("Reset", 158, 280, ResetLine);
            ResetLine();
        }

        void ResetLine()
        {
            field.SelectAll();
            field.InsertText(string.Concat(icons));
            count.Text = $"UTF-16 units remaining    {field.Text.Length}";
        }
    }
}
