# UniText for Unity

**13 playable scenes** · [Run in Unity](#run-in-unity) · [Try WebGL](https://unity.lightside.media/en/unitext/demo) · [82 tasks and 33 C# methods](Reference/README.md)

Each recording shows what changes when you use the controls. Open **C#** to see how the effect works. You can watch and read everything here without a license. Running the scenes requires UniText 3.52.0 or the [30-day trial](https://unity.lightside.media/en/unitext/free-trial).

![Wave and typewriter in Unity](Previews/TextAnimation.webp)

**Wave and typewriter.** Pause WAVE. Six delayed layers freeze together with the reveal below. Replay starts both clocks together. [C#](Assets/UniTextExamples/TextAnimation.cs) · [Scene](Assets/UniTextExamples/TextAnimation.unity) · [Still](Previews/TextAnimation-scene.webp)

## Run in Unity

1. [Install UniText](https://unity.lightside.media/unitext/docs/getting-started) in a Unity project with uGUI. Let it finish compiling. The legacy MIT version 1.0.0 lacks these APIs.
2. [Download the ZIP](https://github.com/LightSideKittens/UniText-Examples/archive/refs/heads/main.zip). Copy the contents of its Assets folder into your project's Assets folder, including the .meta files.
3. Choose **Tools → UniText Examples** or open a scene under Assets/UniTextExamples. Press **Play** in a landscape Game view. The UI is created at runtime. Stop before switching examples.

Start with the script named after the scene. [Panel.cs](Assets/UniTextExamples/Panel.cs) builds the shared UI. The recordings use UniGUI. Standard uGUI draws rectangular controls by default. Enable the scripting define `UNITEXT_EXAMPLES_UNIGUI` only with the matching UniGUI, LightSide Rendering and UniText packages installed.

## Style and typography

| Custom C# tags | Strokes and shadow |
| --- | --- |
| ![Custom C# tags in Unity](Previews/CustomTags.webp) | ![Strokes and shadow in Unity](Previews/PaintLayers.webp) |
| Remove the tags, then apply them. The mint tag changes color. OrbitLetters rotates each glyph around its center. | Step through Pop! one layer at a time to see how two strokes and a shadow build up the lettering. |
| [C#](Assets/UniTextExamples/CustomTags.cs) · [Scene](Assets/UniTextExamples/CustomTags.unity) · [Still](Previews/CustomTags-scene.webp) | [C#](Assets/UniTextExamples/PaintLayers.cs) · [Scene](Assets/UniTextExamples/PaintLayers.unity) · [Still](Previews/PaintLayers-scene.webp) |

| Variable font | Curved baseline |
| --- | --- |
| ![Variable font in Unity](Previews/VariableFont.webp) | ![Curved baseline in Unity](Previews/CurvedText.webp) |
| Switch between Light and Black, then animate the wght axis using one Outfit font file. | Bend ORBIT in either direction. Watch the outer letters tilt with the baseline. |
| [C#](Assets/UniTextExamples/VariableFont.cs) · [Scene](Assets/UniTextExamples/VariableFont.unity) · [Still](Previews/VariableFont-scene.webp) | [C#](Assets/UniTextExamples/CurvedText.cs) · [Scene](Assets/UniTextExamples/CurvedText.unity) · [Still](Previews/CurvedText-scene.webp) |

## Languages and formulas

| Bidirectional text | Math and chemistry |
| --- | --- |
| ![Bidirectional text in Unity](Previews/WritingSystems.webp) | ![Math and chemistry in Unity](Previews/Formulas.webp) |
| Step through Arabic, Hindi, Japanese and Hebrew. Check punctuation and the order of Latin words in RTL text. | Switch between an integral, a sum and a reaction. Compare the source below each expression with the typeset result. |
| [C#](Assets/UniTextExamples/WritingSystems.cs) · [Scene](Assets/UniTextExamples/WritingSystems.unity) · [Still](Previews/WritingSystems-scene.webp) | [C#](Assets/UniTextExamples/Formulas.cs) · [Scene](Assets/UniTextExamples/Formulas.unity) · [Still](Previews/Formulas-scene.webp) |

## Editing and clipboard

| Emoji editing | Japanese and Chinese IME |
| --- | --- |
| ![Emoji editing in Unity](Previews/EmojiEditing.webp) | ![Japanese and Chinese IME in Unity](Previews/Composition.webp) |
| Delete the entire family with one Backspace. Compare four grapheme clusters with the UTF-16 unit count. | Choose a candidate. The draft changes first. Press Enter separately to submit the name. |
| [C#](Assets/UniTextExamples/EmojiEditing.cs) · [Scene](Assets/UniTextExamples/EmojiEditing.unity) · [Still](Previews/EmojiEditing-scene.webp) | [C#](Assets/UniTextExamples/Composition.cs) · [Scene](Assets/UniTextExamples/Composition.unity) · [Still](Previews/Composition-scene.webp) |

| Rich clipboard | Media paste |
| --- | --- |
| ![Rich clipboard in Unity](Previews/RichClipboard.webp) | ![Media paste in Unity](Previews/MediaPaste.webp) |
| Copy the top line. Compare Paste with Plain in the lower field, then undo and redo the last insertion. | Paste a PNG, MP4 and Markdown file. The scene renders the PNG and reports file names and sizes for the other two. |
| [C#](Assets/UniTextExamples/RichClipboard.cs) · [Scene](Assets/UniTextExamples/RichClipboard.unity) · [Still](Previews/RichClipboard-scene.webp) | [C#](Assets/UniTextExamples/MediaPaste.cs) · [Scene](Assets/UniTextExamples/MediaPaste.unity) · [Still](Previews/MediaPaste-scene.webp) |

The IME recording replays composition, commit and submit events in Unity. Test the native candidate window on your target devices. System font coverage and emoji artwork vary by platform.

The paste buttons use a temporary [in-memory clipboard](Assets/UniTextExamples/DemoClipboard.cs) and restore the previous provider. The MP4 is an attachment. The example does not play it.

## 3D geometry and projection

| Text decals | Extruded text |
| --- | --- |
| ![Text decals in Unity](Previews/TextDecals.webp) | ![Extruded text in Unity](Previews/SolidText.webp) |
| Switch between WRAP and LIVE on a turning cylinder. The letters follow the surface. | Compare Flat with Extrude as the word turns. Change the string while the mesh is rotating. |
| [C#](Assets/UniTextExamples/TextDecals.cs) · [Scene](Assets/UniTextExamples/TextDecals.unity) · [Still](Previews/TextDecals-scene.webp) | [C#](Assets/UniTextExamples/SolidText.cs) · [Scene](Assets/UniTextExamples/SolidText.unity) · [Still](Previews/SolidText-scene.webp) |

For decals, enable World Shaders in LightSide settings. For extrusion, enable the UniText 3D module in Project Settings. These scenes were designed for the Built-in Render Pipeline.

## Explore the WebGL demo

| Try in the browser | What to look for |
| --- | --- |
| [Languages](https://unity.lightside.media/en/unitext/demo#languages/mixed) · [Typography](https://unity.lightside.media/en/unitext/demo#typography/variable) | Mixed scripts, fallback and variable font axes |
| [Style](https://unity.lightside.media/en/unitext/demo#style/gold) · [Pixel fonts](https://unity.lightside.media/en/unitext/demo#pixel/large) | Layered effects and pixel-aligned lettering |
| [Motion](https://unity.lightside.media/en/unitext/demo#motion/wave) · [Reveal](https://unity.lightside.media/en/unitext/demo#reveal/typewriter) | Continuous motion versus a timed entrance |
| [Layout](https://unity.lightside.media/en/unitext/demo#layout/balance) · [Inline media](https://unity.lightside.media/en/unitext/demo#media/order) | Line breaks and inline objects |
| [Chat](https://unity.lightside.media/en/unitext/demo#chat/mention) · [Forms](https://unity.lightside.media/en/unitext/demo#forms/signup) | Interactive mentions and input field behavior |
| [Documents](https://unity.lightside.media/en/unitext/demo#document/formulas) · [Solid text](https://unity.lightside.media/en/unitext/demo#solid/gold) | Typeset formulas and extruded geometry |

[All solution guides](https://unity.lightside.media/unitext/solutions) · [Use one label alongside TMP](https://unity.lightside.media/unitext/solutions/migrate-from-textmeshpro#one-label) · [Usage terms and font licenses](NOTICE.md)

[Search by task](Reference/README.md) · [C# recipes](Reference/UniTextRecipes.cs) · [JSON feature index](Reference/features.json)
