# UniText for Unity · Examples and feature reference

**[Explore the full interactive WebGL demo →](https://unity.lightside.media/en/unitext/demo)**<br>
Try the engine in your browser, edit a line and inspect the markup. [Jump to a specific feature](#explore-the-webgl-demo).

**[Browse 82 tasks and 32 C# methods](Reference/README.md)** · [Open the C# file](Reference/UniTextRecipes.cs) · [JSON index](Reference/features.json)

The [developer reference](Reference/README.md) connects tasks to specific guides, API types and WebGL variants. The three runnable scenes below isolate individual techniques from a larger UI. The browser showcase has its own scenes and art. You can **read the code and watch these recordings without installing anything**. To [run the scenes](#run-in-unity), install UniText 3.52.0 or its [30-day trial](https://unity.lightside.media/en/unitext/free-trial).

## 1. How do I animate part of a line and type out the next one?

Watch the gold words **riding the wind**. They move while the white words stay still. The second line appears one grapheme cluster at a time, pauses and starts over.

![Unity capture showing a gold phrase moving in a wave and a second line appearing underneath it](Previews/TextAnimation.webp)

```csharp
title.Styles.Add(Style.Tag(new WaveModifier(), "wave"));
title.Text = "See that ship <wave>riding the wind</wave>?";
```

The tag selects the moving phrase. A separate `RevealModifier` controls how much of the second label is visible. The scene also adds color and sets the wave amplitude.

**Try it.** Open `TextAnimation.unity`. Set **Wave Height** to 0 before Play to isolate the typewriter. Then change **Reveal Seconds** from 2.4 to 5.

[Full C#](Assets/UniTextExamples/TextAnimation.cs) · [Full scene](Previews/TextAnimation-scene.webp) · [Try wave in WebGL](https://unity.lightside.media/en/unitext/demo#motion/wave) · [Try typewriter](https://unity.lightside.media/en/unitext/demo#reveal/typewriter)

## 2. How do I make my own tag in C#?

Click **Apply tags** in `CustomTags.unity`. The same label changes from plain text to an item skill. **Cast** stays fixed. The letters in **Gale Surge** turn jade and alternate jumps. Click **Remove tags** to compare.

![The same Unity label with tags off, on, then off again](Previews/CustomTags.webp)

```csharp
effect.Styles.Add(Style.Tag(new Bounce(), "gust"));
effect.Styles.Add(Style.Tag(new ColorModifier(), "jade", "#80FDE4"));
effect.Text = "Cast <jade><gust>Gale Surge</gust></jade>";
```

`Bounce` is the small class at the top of [CustomTags.cs](Assets/UniTextExamples/CustomTags.cs). Its `OnGlyph` method uses the cluster index to decide which letters move together. The name `gust` is defined by the example.

**Try it.** Remove the opening and closing `gust` tags but leave `jade` in place. The words keep their color and stop moving.

[Full C#](Assets/UniTextExamples/CustomTags.cs) · [Full scene](Previews/CustomTags-scene.webp) · [Write a custom modifier](https://unity.lightside.media/unitext/solutions/custom-text-effects-unity)

## 3. How do I avoid submitting a name while a player is still typing?

In `Composition.unity`, the underline shows that the IME is composing **こはる**. Choosing **小春** ends composition. The welcome line only appears after a separate submission.

<img src="Previews/Composition.webp" width="530" alt="A Japanese reading changes to kanji, the underline clears and submission displays Welcome, 小春!">

| Event | What the example does |
| --- | --- |
| `CompositionStateChanged` | Shows when the player is choosing characters. |
| `ValueChanged` | Clears the previous confirmation when the committed name changes. |
| `Submitted` | Displays the greeting for a nonblank name. |

**Try it.** Click the field, enter a name with a Japanese or Chinese IME, then select a candidate. Check that the name has not been submitted. Press Enter again. Try cancelling the conversion too.

The recording replays input events in Unity to show the field states. It does not record the operating system’s candidate window. Verify your IME on the devices and keyboards you support.

[Full C#](Assets/UniTextExamples/Composition.cs) · [Full scene](Previews/Composition-scene.webp) · [IME guide](https://unity.lightside.media/unitext/solutions/japanese-chinese-ime-unity)

## Run in Unity

1. Create a **uGUI** project. [Install UniText](https://unity.lightside.media/unitext/docs/getting-started) first and let Unity finish compiling. The engine is a commercial dependency. Use the [trial](https://unity.lightside.media/en/unitext/free-trial) for evaluation. Shipping requires a commercial license. The old MIT release 1.0.0 lacks these APIs.
2. [Download the ZIP](https://github.com/LightSideKittens/UniText-Examples/archive/refs/heads/main.zip). Copy the contents of its `Assets` folder into your project’s `Assets` folder. Include the .meta files and the Art folder.
3. In `Assets/UniTextExamples`, open one scene and press **Play**. The UI is created at runtime. An empty scene view before Play is expected. Use a landscape Game view such as 16:10.

[Panel.cs](Assets/UniTextExamples/Panel.cs) handles the artwork, fonts, Canvas and shared UI. Start with the script named after the scene to see the UniText behavior. The code snippets above assume a configured label and the `LightSide` namespace. [Browse all 32 methods by task](Reference/README.md) without importing the example scenes.

**Compatibility.** Windows Editor, Unity 2022.3.62f3 and 6000.6.5f1 with UniText 3.52.0. Only the three scenes and their assets belong in Assets by default. The optional Reference folder holds methods you can copy separately. No engine binaries or registry keys are included.

## Explore the WebGL demo

| Try in the browser | What to look for |
| --- | --- |
| [Languages](https://unity.lightside.media/en/unitext/demo#languages/mixed) · [Typography](https://unity.lightside.media/en/unitext/demo#typography/variable) | Mixed scripts, fallback and variable font axes |
| [Style](https://unity.lightside.media/en/unitext/demo#style/gold) · [Pixel fonts](https://unity.lightside.media/en/unitext/demo#pixel/large) | Layered effects and pixel-aligned lettering |
| [Motion](https://unity.lightside.media/en/unitext/demo#motion/wave) · [Reveal](https://unity.lightside.media/en/unitext/demo#reveal/typewriter) | Continuous motion versus a timed entrance |
| [Layout](https://unity.lightside.media/en/unitext/demo#layout/balance) · [Inline media](https://unity.lightside.media/en/unitext/demo#media/order) | Line breaks and inline objects |
| [Chat](https://unity.lightside.media/en/unitext/demo#chat/mention) · [Forms](https://unity.lightside.media/en/unitext/demo#forms/signup) | Interactive mentions and input field behavior |
| [Documents](https://unity.lightside.media/en/unitext/demo#document/formulas) · [Solid text](https://unity.lightside.media/en/unitext/demo#solid/gold) | Typeset formulas and extruded geometry |

[All solution guides](https://unity.lightside.media/unitext/solutions) · [Use one label alongside TMP](https://unity.lightside.media/unitext/solutions/migrate-from-textmeshpro#one-label) · [Usage terms and font license](NOTICE.md)
