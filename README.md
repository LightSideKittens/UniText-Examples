# UniText examples for Unity

Three small, runnable scenes. Browse the C# and previews here or [try the engine in your browser](https://unity.lightside.media/en/unitext/demo#motion/wave).

**Install UniText Folio before importing these scenes.** These examples target **3.52.0**. The engine is a separate commercial dependency. The [30-day evaluation](https://unity.lightside.media/en/unitext/free-trial) works for testing. Shipping with Folio requires a commercial license. The older MIT release of UniText 1.0.0 lacks the APIs used here.

## Run a scene

1. In a new Unity project with uGUI, [install UniText](https://unity.lightside.media/unitext/docs/getting-started) and let the package manager resolve dependencies.
2. [Download the examples](https://github.com/LightSideKittens/UniText-Examples/archive/refs/heads/main.zip). Copy the contents of the extracted Assets folder into your project’s Assets folder, including the .meta files. Keep the Art folder next to the scripts.
3. Open one scene in Assets/UniTextExamples and press Play. The interface is built at runtime. Use a landscape Game view, ideally 16:10.

Verified with the UniText 3.52.0 release source and LightSide Core 8.1.0 on Windows in Unity 2022.3.62f3 and 6000.6.5f1. Verification covered script compilation, loading the serialized scenes, rendering in Play Mode and inserting committed Japanese text. Native candidate selection and mobile keyboards require device testing.

## Dialogue with a typewriter reveal

![A courier speaks while an airship approaches a floating city](Previews/TextAnimation.webp)

Open **TextAnimation.unity**. The word “ship” moves independently of the second line. That line reveals over 2.1 seconds and repeats every seven seconds. Adjust the reveal duration and watch a different line break or translation play out.

[Read the C#](Assets/UniTextExamples/TextAnimation.cs) · [Animation guide](https://unity.lightside.media/unitext/solutions/typewriter-text-animation-unity)

## A custom tag for a weapon effect

![A legendary bow with a highlighted effect description](Previews/CustomTags.webp)

Open **CustomTags.unity**. The custom gust tag offsets glyphs in the highlighted word. Change the 6-pixel height in Bounce.ResolveParams or remove the tag while keeping the color. The base label remains stationary.

[Read the C#](Assets/UniTextExamples/CustomTags.cs) · [Write a custom modifier](https://unity.lightside.media/unitext/solutions/custom-text-effects-unity)

## Japanese and Chinese input

![A fox naming screen with a Japanese name](Previews/Composition.webp)

Open **Composition.unity**, click the name field, and use a Japanese or Chinese keyboard. Select a candidate and confirm the name. The scene listens for composition, committed edits and submission separately. The limit is ten grapheme clusters. Choose an OS with fonts for the characters you enter.

[Read the C#](Assets/UniTextExamples/Composition.cs) · [IME guide](https://unity.lightside.media/unitext/solutions/japanese-chinese-ime-unity)

## Reuse

[Panel.cs](Assets/UniTextExamples/Panel.cs) sets up the Canvas, fonts and artwork. Each scene keeps its text behavior in its own script. The scenes contain no engine binaries, package registry credentials or project settings. The Outfit fonts are distributed under the [SIL Open Font License](Assets/UniTextExamples/Art/OFL.txt). The backgrounds are original AI-generated artwork. See [usage terms](NOTICE.md).
