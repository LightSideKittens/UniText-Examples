using LightSide;
using UnityEngine;

namespace UniTextExamples
{
    public sealed class RichClipboard : Panel
    {
        readonly DemoClipboard memory = new DemoClipboard();
        UniTextEditable source, destination;
        UniText state;

        void Start()
        {
            Begin("Rich clipboard", "EDIT", Mint);
            source = Field(126);
            destination = Field(-121);
            source.Text = "Keep <color=#DEFD61><i>my</i></color> <color=#FF598A><u>style.</u></color>";
            state = Label("Choose Copy to begin", 32, 0, 2, 1040, Mint, true);
            ActionButton("Copy", -436, 192, Copy);
            ActionButton("Paste", -218, 192, () => Paste(false));
            ActionButton("Plain", 0, 192, () => Paste(true));
            ActionButton("Undo", 218, 192, () => { destination.Undo(); state.Text = "Undo"; });
            ActionButton("Redo", 436, 192, () => { destination.Redo(); state.Text = "Redo"; });
        }

        UniTextEditable Field(float y)
        {
            Surface("Editable label", 0, y, 1000, 142, Slate);
            var label = Label("", 87, 0, y, 980, Paper, true);
            label.Styles.Add(Style.Tag(new ColorModifier(), "color"));
            label.Styles.Add(Style.Tag(new ItalicModifier(), "i"));
            label.Styles.Add(Style.Tag(new UnderlineModifier(), "u"));
            label.gameObject.AddComponent<UniTextSelectable>();
            return label.gameObject.AddComponent<UniTextEditable>();
        }

        void Copy()
        {
            source.SelectAll();
            memory.Use(source.Copy);
            state.Text = "Copied to the sample clipboard";
        }

        void Paste(bool plain)
        {
            if (!memory.HasContent()) { state.Text = "Copy the source first"; return; }
            // Start with an empty field so a plain paste cannot inherit styles from the selection.
            destination.Text = "";
            if (plain) memory.Use(destination.PastePlain);
            else memory.Use(destination.Paste);
            state.Text = plain ? "Pasted without formatting" : "Pasted with formatting";
        }
    }
}
