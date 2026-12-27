using LightSide;
using UnityEngine;
using UnityEngine.EventSystems;
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
using UnityEngine.InputSystem.UI;
#endif

namespace UniTextExamples
{
    public sealed class Composition : Panel
    {
        protected override void Start()
        {
            base.Start();
            if (EventSystem.current == null)
            {
                var es = new GameObject("Input", typeof(EventSystem));
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
                es.AddComponent<InputSystemUIInputModule>();
#else
                es.AddComponent<StandaloneInputModule>();
#endif
            }
            Line("S P I R I T     P A C T", -406, 170, 15, 405, Gold, true);
            Line("Name your fox", -409, 106, 54, 440, Paper, true);
            Line("Choose the name your companion will answer to.", -405, 52, 18, 465, Secondary);
            Box("Ink", -219, -25, 372, 70, new Color(0.035f, 0.05f, 0.16f, 0.85f));
            Rule(-405, -60, 372);
            var hint = Line("Enter a name", -385, -25, 24, 334, Secondary);
            var field = Line("", -385, -25, 29, 334, Paper);
            var state = Line("Press Enter to confirm", -405, -103, 18, 450, Gold);
            var result = Line("", -405, -169, 26, 448, Paper, true);
            field.raycastTarget = true;
            field.gameObject.AddComponent<UniTextSelectable>();
            var edit = field.gameObject.AddComponent<UniTextEditable>();
            edit.Behaviors.Add(new SingleLineBehavior());
            edit.Behaviors.Add(new LengthLimitBehavior { Limit = 10 });
            edit.CompositionStateChanged += active =>
            {
                hint.enabled = !active && string.IsNullOrEmpty(edit.Text);
                state.Text = active ? "Choosing characters…" : "Press Enter to confirm";
            };
            edit.ValueChanged += value =>
            {
                hint.enabled = value.Length == 0;
                result.Text = "";
            };
            edit.Submitted += value =>
            {
                if (string.IsNullOrWhiteSpace(value)) return;
                result.Text = "Welcome, " + value.Trim() + "!";
                state.Text = "Pact sealed";
            };
        }
    }
}
