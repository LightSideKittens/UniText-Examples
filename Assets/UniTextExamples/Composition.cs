using LightSide;
using UnityEngine;

namespace UniTextExamples
{
    public sealed class Composition : Panel
    {
        void Start()
        {
            Begin("Japanese / Chinese IME", "EDIT", Mint);
            var prompt = Label("Type a name with your IME", 39, 0, 177, 1100, Paper, true);
            Surface("Field", 0, 38, 940, 147, Slate);
            var text = Label("", 75, 0, 38, 895, Paper, system: true);
            text.raycastTarget = true;
            var hint = Label("Click to type", 36, 0, 38, 880, Muted);
            text.gameObject.AddComponent<UniTextSelectable>();
            var field = text.gameObject.AddComponent<UniTextEditable>();
            field.Behaviors.Add(new SingleLineBehavior());
            field.Behaviors.Add(new LengthLimitBehavior { Limit = 8 });

            var committed = Label("Draft is empty", 34, -255, -142, 500, Lilac, system: true);
            var submitted = Label("Not submitted", 34, 255, -142, 500, Mint, system: true);
            field.CompositionStateChanged += active =>
            {
                hint.enabled = !active && field.Text.Length == 0;
                prompt.Text = active ? "Choosing a candidate" : "Press Enter to submit";
            };
            field.ValueChanged += value =>
            {
                hint.enabled = value.Length == 0;
                committed.Text = value.Length == 0 ? "Draft is empty" : "Draft   " + value;
                submitted.Text = "Not submitted";
                prompt.Text = "Press Enter to submit";
            };
            field.Submitted += value =>
            {
                if (string.IsNullOrWhiteSpace(value)) { prompt.Text = "Choose a name first"; return; }
                submitted.Text = "Submitted   " + value;
                prompt.Text = "Name confirmed";
            };
            ActionButton("Clear", 0, 235, () =>
            {
                field.Text = "";
                hint.enabled = true;
                committed.Text = "Draft is empty";
                submitted.Text = "Not submitted";
                prompt.Text = "Type a name with your IME";
            });
        }
    }
}
