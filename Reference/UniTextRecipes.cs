using System.Collections.Generic;
using System.Text;
using LightSide;
using UnityEngine;

public static class UniTextRecipes
{
    public static void World(UniTextWorld sign)
    {
        sign.Text = "Gate 14";
        sign.FontSize = 32;
    }
    public static void Choose(UniText label)
    {
        label.Text = "Rina  •  مرحبا  •  12:45  •  👋🏽";
    }
    public static void System(UniText label)
    {
        label.Font = null;
        label.FontStack = null;
        label.Text = "Tokyo 東京   القاهرة   София";
    }
    public static UniTextFont Runtime(UniText label, byte[] fontBytes)
    {
        var face = UniTextFont.CreateFontAsset(fontBytes);
        label.Font = face;
        return face;
    }
    public static void Features(UniText label)
    {
        label.Styles.Add(Style.Tag(new FontFeatureModifier(), "feature"));
        label.Text = "Score <feature=tnum>0188</feature>";
    }
    public static void Measure(UniText label, float panelWidth, float padding)
    {
        float width = Mathf.Max(1f, panelWidth - 2f * padding);
        var size = label.MeasureText(new TextMeasureOptions { maxWidth = width });
        Debug.Log(size);
    }
    public static void Balance(UniText title)
    {
        title.WordWrap = true;
        title.Styles.Add(Style.WholeText(new BalanceModifier()));
        title.Text = "A new expedition begins at sunrise";
    }
    public static void Fit(UniText path)
    {
        path.WordWrap = false;
        path.Styles.Add(Style.WholeText(new EllipsisModifier(), "0.5"));
        path.Text = "Campaign/Chapter-12/Saves/slot-03.json";
    }
    public static void Curve(UniText badge)
    {
        badge.Styles.Add(Style.WholeText(new ArcModifier()));
        badge.Text = "NORTH STAR";
    }
    public static void Reveal(UniText label, float elapsed, float duration)
    {
        var reveal = label.GetModifier<RevealModifier>();
        reveal.Collapse = false;
        float progress = duration <= 0 ? 1f : Mathf.Clamp01(elapsed / duration);
        reveal.Front = UnitValue.Percent(100f * progress);
    }
    public static void Timeline(UniText text)
    {
        var phased = new List<IPhaseModifier>();
        text.GetModifiers(phased);
        foreach (var modifier in phased) modifier.Clock = PlaybackClock.Manual;
    }
    public static void Ticker(UniText label)
    {
        label.WordWrap = false;
        var ticker = new MarqueeModifier { Mode = MarqueeMode.PingPong };
        label.Styles.Add(Style.WholeText(ticker));
    }
    public static System.IDisposable Parameters(UniText text)
    {
        text.Styles.Add(Style.Tag(new ColorModifier(), "color"));
        text.Text = "Stock <color #alert>low</color>, restock <color #alert>today</color>";

        var color = text.GetModifier<ColorModifier>();
        var alert = color.Ranges().WhereLabel("alert").Own(ColorModifier.Param.Color);
        alert.Value = new Color32(255, 64, 64, 255);
        return alert;
    }
    public static void Preset(UniText text)
    {
        text.Styles.Add(Style.Tag(new BoldModifier(), "b"));
        text.Styles.Add(Style.Tag(new ColorModifier(), "warning", "#FF0000"));
        text.Text = "<warning>Low fuel</warning> — return to base";
    }
    public static void Spoiler(UniText label)
    {
        label.Text = "The key is <spoiler>under the clock</spoiler>.";
    }
    public static string Selection(UniTextSelectable selectable)
    {
        selectable.SelectAll();
        return selectable.GetSelectedText();
    }
    public static void Editor(UniTextEditable field, bool redo)
    {
        if (redo) field.Redo();
        else field.Undo();
    }
    public static void Clipboard(UniTextEditable field, bool plain)
    {
        if (plain) field.PastePlain();
        else field.Paste();
    }
    public static void Composer(UniTextEditable field)
    {
        field.Behaviors.Add(new SubmitKeyBehavior());
        field.Submitted += message =>
        {
            if (string.IsNullOrWhiteSpace(message)) return;
            // Queue one message here. Clear after delivery succeeds.
        };
    }
    public static void Keyboard(UniTextEditable field)
    {
        field.Behaviors.Add(new KeyboardAvoidanceBehavior());
    }
    public static void Password(UniTextEditable field)
    {
        field.Behaviors.Add(new PasswordBehavior());
        field.Behaviors.Add(new SelectAllOnFocusBehavior());
    }
    public static void Validate(UniTextEditable field, InputValidatorBase validator)
    {
        field.Behaviors.Add(new EmailFilter());
        field.Behaviors.Add(validator);
        field.Behaviors.Add(new AutoValidateBehavior());
        field.Behaviors.Add(new SupportingTextDecorator());
    }
    public static InputMaskBehavior Mask(UniTextEditable field)
    {
        var mask = new InputMaskBehavior { Pattern = "##/##" };
        field.Behaviors.Add(mask);
        return mask;
    }
    public static void Counter(UniTextEditable field)
    {
        field.Behaviors.Add(new LengthLimitBehavior { Limit = 10 });
        field.Behaviors.Add(new CharacterCounterDecorator());
    }
    public static void Chemistry(UniText label)
    {
        label.Text = @"Water forms by $\ce{2H2 + O2 -> 2H2O}$.";
    }
    public static void Ruby(UniText label)
    {
        label.Styles.Add(Style.FromSource(new RubyParseRule(), new RubyModifier()));
        label.Text = "<ruby=かんじ>漢字</ruby>を読む";
    }
    public static void Large(UniText text, string path)
    {
        var document = FileTextSource.Load(path, text.ScanProfile);
        text.SetDocument(document, takeOwnership: true);
    }
    public static void Semantics(UniText text)
    {
        text.FollowTextScale = true;
        var tree = UniTextSemantics.For(text);
        foreach (var node in tree.Nodes) Debug.Log(node);
    }
#if UNITEXT_3D
    public static void Bevel(UniText3D text)
    {
        var bevel = Text3DBevel.Default;
        bevel.shape = Text3DBevelShape.Chamfer;
        bevel.width = bevel.height = 0.03f;
        text.FrontBevel = bevel;
        text.Depth = 0.3f;
    }
#endif
#if UNITEXT_3D
    public static void Bend(UniText3D text)
    {
        var bend = Text3DDeformer.Default;
        bend.kind = Text3DDeformerKind.Bend;
        bend.angle = 120f;
        text.Styles.Add(Style.WholeText(new Deform3DModifier { Deformer = bend }));
    }
#endif
#if UNITEXT_3D
    public static void Attach(UniText3D text, GameObject[] candlePrefabs)
    {
        var candles = new Attach3DModifier { Placement = Text3DAttachPlacement.Top };
        candles.Prefabs.ReplaceAll(candlePrefabs);
        text.Styles.Add(Style.Tag(candles, "candles"));
        text.Text = "<candles>WISH</candles>";
    }
#endif
#if UNITEXT_3D
    public static void Bake(UniText3D sign)
    {
        sign.Text = "Harbor";
        sign.Depth = 0.15f;
        // Bake the finished sign from the component context menu.
    }
#endif
    public static void Updates(UniText label, StringBuilder buffer, int score)
    {
        buffer.Clear();
        buffer.Append("Score  ").Append(score);
        label.SetText(buffer);
    }
}
