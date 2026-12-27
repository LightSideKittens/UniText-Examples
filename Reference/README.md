# UniText for Unity · Developer reference

Version **3.52.0** · 82 tasks · 33 C# methods · 12 WebGL scenes.

Choose a task below. **C#** jumps to a method in [UniTextRecipes.cs](UniTextRecipes.cs). **Guide** covers setup and limitations. **Demo** opens a related WebGL example, which may use additional assets or settings.

The methods require the current UniText package. They assume the caller supplies the components and project assets. Copy the file into Assets once, or copy a method into an existing class with the imports at the top. Enable the optional 3D module for the methods under UNITEXT_3D. Register styles and input behaviors once, not every frame.

[Runnable scenes](../README.md) · [Search the reference](https://unity.lightside.media/unitext/features) · [Machine-readable index](features.json)

[Start a project](#start-a-project) · [Languages and scripts](#languages-and-scripts) · [Fonts and emoji](#fonts-and-emoji) · [Layout and measurement](#layout-and-measurement) · [Paint and styling](#paint-and-styling) · [Animation and timing](#animation-and-timing) · [Custom code and tags](#custom-code-and-tags) · [Interaction and inline media](#interaction-and-inline-media) · [Editing and clipboard](#editing-and-clipboard) · [Forms and validation](#forms-and-validation) · [Mathematics and structured text](#mathematics-and-structured-text) · [Documents and accessibility](#documents-and-accessibility) · [3D and surfaces](#3d-and-surfaces) · [Build and runtime](#build-and-runtime)

## Start a project

Choose a renderer for each surface and keep a common text model.

| Task | API | Example |
| --- | --- | --- |
| **Canvas labels**. Create a HUD label inside a RectTransform. Test your longest translation before locking the panel width. | [`UniText`](https://unity.lightside.media/unitext/docs/api/UniText) | [Guide](https://unity.lightside.media/unitext/solutions/textmeshpro-alternative) · [Demo](https://unity.lightside.media/en/unitext/demo#languages/mixed) |
| **World-space labels**. Attach a nameplate to an object without a Canvas. Select a world material for the active render pipeline. | [`UniTextWorld`](https://unity.lightside.media/unitext/docs/api/UniTextWorld) | [C#](UniTextRecipes.cs#L8-L12) · [Guide](https://unity.lightside.media/unitext/solutions/world-space-text-unity#world) |
| **Automatic TMP migration**. Scan a copy of an existing project, run the supported conversions and review blocked items. | [`UniText`](https://unity.lightside.media/unitext/docs/api/UniText) | [Guide](https://unity.lightside.media/unitext/solutions/migrate-from-textmeshpro) |
| **Unity Localization**. Bind a string table to the label and change locales at runtime. Keep style tags in the translation. | [`UniText`](https://unity.lightside.media/unitext/docs/api/UniText) | [Guide](https://unity.lightside.media/unitext/solutions/unity-localization) · [Demo](https://unity.lightside.media/en/unitext/demo#languages/mixed) |
| **New project or existing UI**. Compare the work required for standard UI, advanced shaping and a mixed project with shared prefabs. | [`UniTextBase`](https://unity.lightside.media/unitext/docs/api/UniTextBase) | [C#](UniTextRecipes.cs#L13-L16) · [Guide](https://unity.lightside.media/unitext/solutions/textmeshpro-alternative#choose) |

## Languages and scripts

Shape text, resolve direction and pick a font for each run.

| Task | API | Example |
| --- | --- | --- |
| **Arabic shaping**. Keep letters joined while preserving the direction of embedded numbers and names. | [`DirectionModifier`](https://unity.lightside.media/unitext/docs/api/DirectionModifier) | [Guide](https://unity.lightside.media/unitext/solutions/arabic-text-unity) · [Demo](https://unity.lightside.media/en/unitext/demo#languages/arabic) |
| **Mixed Hebrew and English**. Keep a Latin SKU and its digits readable inside a right-to-left sentence. | [`DirectionModifier`](https://unity.lightside.media/unitext/docs/api/DirectionModifier) | [Guide](https://unity.lightside.media/unitext/solutions/hebrew-rtl-text-unity) · [Demo](https://unity.lightside.media/en/unitext/demo#languages/hebrew) |
| **Indic conjuncts**. Shape Devanagari glyphs in context. Check the actual font for the conjuncts your translations use. | [`Shaper`](https://unity.lightside.media/unitext/docs/api/Shaper) | [Guide](https://unity.lightside.media/unitext/solutions/hindi-indic-scripts-unity) · [Demo](https://unity.lightside.media/en/unitext/demo#languages/hindi) |
| **Dictionary line breaking**. Register the matching dictionary and test wrapping in a narrow dialogue box. | [`LanguageModifier`](https://unity.lightside.media/unitext/docs/api/LanguageModifier) | [Guide](https://unity.lightside.media/unitext/solutions/thai-line-breaking-unity) · [Demo](https://unity.lightside.media/en/unitext/demo#languages/thai) |
| **Chinese and Japanese fonts**. Choose a language-specific font and compare build size with the characters actually bundled. | [`UniTextFontStack`](https://unity.lightside.media/unitext/docs/api/UniTextFontStack) | [Guide](https://unity.lightside.media/unitext/solutions/cjk-fonts-build-size-unity) · [Demo](https://unity.lightside.media/en/unitext/demo#languages/japanese) |
| **Right-to-left UI**. Plan how to handle direction, mixed-script editing and existing reversed strings during migration. | [`DirectionModifier`](https://unity.lightside.media/unitext/docs/api/DirectionModifier) | [Guide](https://unity.lightside.media/unitext/solutions/rtltmpro-alternative) · [Demo](https://unity.lightside.media/en/unitext/demo#languages/arabic) |

## Fonts and emoji

Load faces, tune axes and choose fallbacks for missing glyphs.

| Task | API | Example |
| --- | --- | --- |
| **System fonts**. Use installed device fonts for coverage. Font availability varies between platforms. | [`UniTextSystemFont`](https://unity.lightside.media/unitext/docs/api/UniTextSystemFont) | [C#](UniTextRecipes.cs#L17-L22) · [Guide](https://unity.lightside.media/unitext/solutions/runtime-font-loading-unity#system) · [Demo](https://unity.lightside.media/en/unitext/demo#languages/mixed) |
| **Runtime font loading**. Preview a local TTF or OTF file without baking an atlas. Keep the face alive for every label that uses it. | [`UniTextFont`](https://unity.lightside.media/unitext/docs/api/UniTextFont) | [C#](UniTextRecipes.cs#L23-L28) · [Guide](https://unity.lightside.media/unitext/solutions/runtime-font-loading-unity#runtime) · [Demo](https://unity.lightside.media/en/unitext/demo#languages/mixed) |
| **Missing characters**. Check fallback order before adding another large font to a build. | [`UniTextFontStack`](https://unity.lightside.media/unitext/docs/api/UniTextFontStack) | [Guide](https://unity.lightside.media/unitext/solutions/missing-characters-unity) · [Demo](https://unity.lightside.media/en/unitext/demo#languages/chinese) |
| **Color emoji**. Render skin tones, flags and joined sequences. On the web the browser supplies the emoji repertoire. | [`EmojiFont`](https://unity.lightside.media/unitext/docs/api/EmojiFont) | [Guide](https://unity.lightside.media/unitext/solutions/color-emoji-unity) · [Demo](https://unity.lightside.media/en/unitext/demo#languages/emoji) |
| **Variable font axes**. Interpolate width and weight from a variable font that defines the requested axes. | [`VariationModifier`](https://unity.lightside.media/unitext/docs/api/VariationModifier) | [Guide](https://unity.lightside.media/unitext/solutions/variable-fonts-unity) · [Demo](https://unity.lightside.media/en/unitext/demo#typography/variable) |
| **OpenType features**. Switch kerning, ligatures, tabular digits and stylistic sets for selected text ranges. | [`FontFeatureModifier`](https://unity.lightside.media/unitext/docs/api/FontFeatureModifier) | [C#](UniTextRecipes.cs#L29-L33) · [Guide](https://unity.lightside.media/unitext/solutions/opentype-features-unity#features) · [Demo](https://unity.lightside.media/en/unitext/demo#typography/features) |
| **Pixel typography**. Keep glyphs and effects aligned to the pixel grid, including during motion. | [`UniTextFont`](https://unity.lightside.media/unitext/docs/api/UniTextFont) | [Guide](https://unity.lightside.media/unitext/solutions/pixel-fonts-unity) · [Demo](https://unity.lightside.media/en/unitext/demo#pixel/large) |

## Layout and measurement

Fit text to a changing frame without guessing the size from character counts.

| Task | API | Example |
| --- | --- | --- |
| **Measure before rendering**. Measure the label with a width constraint before sizing a dialogue bubble. | [`TextMeasureOptions`](https://unity.lightside.media/unitext/docs/api/TextMeasureOptions) | [C#](UniTextRecipes.cs#L34-L39) · [Guide](https://unity.lightside.media/unitext/solutions/text-overflow-unity#measure) · [Demo](https://unity.lightside.media/en/unitext/demo#layout/fit) |
| **Balanced headings**. Redistribute words between lines to reduce a short final line in titles. | [`BalanceModifier`](https://unity.lightside.media/unitext/docs/api/BalanceModifier) | [C#](UniTextRecipes.cs#L40-L45) · [Guide](https://unity.lightside.media/unitext/solutions/text-overflow-unity#balance) · [Demo](https://unity.lightside.media/en/unitext/demo#layout/balance) |
| **Auto size and fitting**. Decide whether a HUD label should shrink, change tracking or truncate when space runs out. | [`TrackingFitStep`](https://unity.lightside.media/unitext/docs/api/TrackingFitStep) | [C#](UniTextRecipes.cs#L46-L51) · [Guide](https://unity.lightside.media/unitext/solutions/text-overflow-unity#fit) · [Demo](https://unity.lightside.media/en/unitext/demo#layout/fit) |
| **Ellipsis**. Show that a clipped text continues. Keep the full string available for selection or a detail view. | [`EllipsisModifier`](https://unity.lightside.media/unitext/docs/api/EllipsisModifier) | [Guide](https://unity.lightside.media/unitext/solutions/text-overflow-unity) · [Demo](https://unity.lightside.media/en/unitext/demo#layout/ellipsis) |
| **Curved and arched text**. Place a title along an arc or a curve and test it with descenders and accents. | [`ArcModifier`](https://unity.lightside.media/unitext/docs/api/ArcModifier) | [C#](UniTextRecipes.cs#L52-L56) · [Guide](https://unity.lightside.media/unitext/solutions/curved-text-unity#curve) · [Demo](https://unity.lightside.media/en/unitext/demo#layout/curve) |
| **Tracking and word spacing**. Control the space between letters and words while keeping paragraph rhythm separate. | [`LetterSpacingModifier`](https://unity.lightside.media/unitext/docs/api/LetterSpacingModifier) | [Guide](https://unity.lightside.media/unitext/solutions/text-overflow-unity) · [Demo](https://unity.lightside.media/en/unitext/demo#typography/spacing) |
| **Numbered and nested lists**. Align a wrapped list item with its text while keeping the marker separate. | [`ListModifier`](https://unity.lightside.media/unitext/docs/api/ListModifier) | [Guide](https://unity.lightside.media/unitext/solutions/markdown-text-unity) · [Demo](https://unity.lightside.media/en/unitext/demo#layout/lists) |

## Paint and styling

Stack materials, decorations and fills on the same glyphs.

| Task | API | Example |
| --- | --- | --- |
| **Gradients and patterned fills**. Use a shared paint for several labels and inspect how projection changes the scale of the pattern. | [`FillModifier`](https://unity.lightside.media/unitext/docs/api/FillModifier) | [Guide](https://unity.lightside.media/unitext/solutions/text-outline-shadow-gradient-unity) · [Demo](https://unity.lightside.media/en/unitext/demo#style/gold) |
| **Shadows and inner shadows**. Separate the shadow offset from the outline so small glyphs keep their counters open. | [`ShadowModifier`](https://unity.lightside.media/unitext/docs/api/ShadowModifier) | [Guide](https://unity.lightside.media/unitext/solutions/text-outline-shadow-gradient-unity) · [Demo](https://unity.lightside.media/en/unitext/demo#style/layers) |
| **Glow and neon**. Keep the fill legible over a dark scene and let a second layer supply the glow. | [`GlowModifier`](https://unity.lightside.media/unitext/docs/api/GlowModifier) | [Guide](https://unity.lightside.media/unitext/solutions/text-outline-shadow-gradient-unity) · [Demo](https://unity.lightside.media/en/unitext/demo#style/neon) |
| **Sticker edges**. Build a sticker around a word and compare the joined shape with individual glyph edges. | [`StickerModifier`](https://unity.lightside.media/unitext/docs/api/StickerModifier) | [Guide](https://unity.lightside.media/unitext/solutions/text-outline-shadow-gradient-unity) · [Demo](https://unity.lightside.media/en/unitext/demo#style/sticker) |
| **Highlight ranges**. Draw a highlight behind a selected run and check the joins when it wraps to two lines. | [`HighlightModifier`](https://unity.lightside.media/unitext/docs/api/HighlightModifier) | [Guide](https://unity.lightside.media/unitext/solutions/custom-text-effects-unity) |
| **Shared style presets**. Give every dialogue label the same tag vocabulary without copying per-component setup. | [`StylePreset`](https://unity.lightside.media/unitext/docs/api/StylePreset) | [C#](UniTextRecipes.cs#L86-L91) · [Guide](https://unity.lightside.media/unitext/solutions/custom-text-effects-unity#preset) · [Demo](https://unity.lightside.media/en/unitext/demo#style/fire) |

## Animation and timing

Reveal dialogue, animate a word or drive a timeline from code.

| Task | API | Example |
| --- | --- | --- |
| **Wave, shake and bounce**. Bind a continuous motion modifier to just one word while the rest stays fixed. | [`WaveModifier`](https://unity.lightside.media/unitext/docs/api/WaveModifier) | [Guide](https://unity.lightside.media/unitext/solutions/typewriter-text-animation-unity) · [Demo](https://unity.lightside.media/en/unitext/demo#motion/wave) |
| **Typewriter reveal**. Animate a reveal front instead of cutting the source string on every frame. | [`RevealModifier`](https://unity.lightside.media/unitext/docs/api/RevealModifier) | [C#](UniTextRecipes.cs#L57-L63) · [Guide](https://unity.lightside.media/unitext/solutions/typewriter-text-animation-unity#reveal) · [Demo](https://unity.lightside.media/en/unitext/demo#reveal/typewriter) |
| **Animator and timelines**. Drive several modifier parameters from a single playhead for a repeatable animation. | [`UniTextDriver`](https://unity.lightside.media/unitext/docs/api/UniTextDriver) | [C#](UniTextRecipes.cs#L64-L69) · [Guide](https://unity.lightside.media/unitext/solutions/typewriter-text-animation-unity#timeline) · [Demo](https://unity.lightside.media/en/unitext/demo#motion/pulse) |
| **Scrolling marquee**. Scroll a long title through a Canvas rectangle and leave short titles still. | [`MarqueeModifier`](https://unity.lightside.media/unitext/docs/api/MarqueeModifier) | [C#](UniTextRecipes.cs#L70-L75) · [Guide](https://unity.lightside.media/unitext/solutions/scrolling-text-unity#ticker) · [Demo](https://unity.lightside.media/en/unitext/demo#motion/marquee) |
| **Glitch and scramble**. Create an interrupted signal on one label and test readability when the effect stops. | [`GlitchModifier`](https://unity.lightside.media/unitext/docs/api/GlitchModifier) | [Guide](https://unity.lightside.media/unitext/solutions/typewriter-text-animation-unity) · [Demo](https://unity.lightside.media/en/unitext/demo#motion/glitch) |
| **Letter entrances**. Compare fade, flip, spiral and other ways for a line to appear. | [`FadeRevealHandler`](https://unity.lightside.media/unitext/docs/api/FadeRevealHandler) | [Guide](https://unity.lightside.media/unitext/solutions/typewriter-text-animation-unity) · [Demo](https://unity.lightside.media/en/unitext/demo#reveal/spiral) |

## Custom code and tags

Make a word behave differently without changing every label in the project.

| Task | API | Example |
| --- | --- | --- |
| **Custom C# effects**. Define a tag and move selected glyphs with a modifier that uses cluster indices. | [`BaseModifier`](https://unity.lightside.media/unitext/docs/api/BaseModifier) | [Guide](https://unity.lightside.media/unitext/solutions/custom-text-effects-unity) · [Demo](https://unity.lightside.media/en/unitext/demo#motion/bounce) |
| **Named ranges**. Identify several pieces of a label by name and drive their color at runtime. | [`ColorModifier`](https://unity.lightside.media/unitext/docs/api/ColorModifier) | [C#](UniTextRecipes.cs#L76-L85) · [Guide](https://unity.lightside.media/unitext/solutions/custom-text-effects-unity#parameters) |
| **Custom parsing rules**. Choose which markup is active and keep literal brackets visible where users enter text. | [`TagRule`](https://unity.lightside.media/unitext/docs/api/TagRule) | [Guide](https://unity.lightside.media/unitext/solutions/custom-text-effects-unity) |
| **Range state transitions**. Change existing parameters when a range is hovered, pressed or otherwise selected. | [`RangeStateRule`](https://unity.lightside.media/unitext/docs/api/RangeStateRule) | [Guide](https://unity.lightside.media/unitext/solutions/clickable-links-unity) · [Demo](https://unity.lightside.media/en/unitext/demo#chat/mention) |
| **Custom materials**. Use a compatible material for a special rendering pass. Verify clipping and stencil handling. | [`MaterialModifier`](https://unity.lightside.media/unitext/docs/api/MaterialModifier) | [Guide](https://unity.lightside.media/unitext/solutions/text-outline-shadow-gradient-unity) |

## Interaction and inline media

Connect text spans to actions, selection and UI objects.

| Task | API | Example |
| --- | --- | --- |
| **Links, mentions and tooltips**. Make a name interactive without splitting the sentence into separate labels. | [`LinkModifier`](https://unity.lightside.media/unitext/docs/api/LinkModifier) | [Guide](https://unity.lightside.media/unitext/solutions/clickable-links-unity) · [Demo](https://unity.lightside.media/en/unitext/demo#chat/mention) |
| **Spoilers and hidden text**. Let a player reveal a clue on demand while keeping surrounding text in the same layout. | [`SpoilerModifier`](https://unity.lightside.media/unitext/docs/api/SpoilerModifier) | [C#](UniTextRecipes.cs#L92-L95) · [Guide](https://unity.lightside.media/unitext/solutions/clickable-links-unity#spoiler) |
| **Inline icons**. Keep an inventory icon aligned with a line of localized text and its baseline. | [`SpriteModifier`](https://unity.lightside.media/unitext/docs/api/SpriteModifier) | [Guide](https://unity.lightside.media/unitext/solutions/inline-images-icons-unity) · [Demo](https://unity.lightside.media/en/unitext/demo#media/order) |
| **Embedded UI objects**. Reserve space for a button prompt that changes with the active input device. | [`ObjModifier`](https://unity.lightside.media/unitext/docs/api/ObjModifier) | [Guide](https://unity.lightside.media/unitext/solutions/inline-images-icons-unity) · [Demo](https://unity.lightside.media/en/unitext/demo#media/prompts) |
| **Selectable text**. Allow copying a line of text while keeping it read-only. | [`UniTextSelectable`](https://unity.lightside.media/unitext/docs/api/UniTextSelectable) | [C#](UniTextRecipes.cs#L96-L100) · [Guide](https://unity.lightside.media/unitext/solutions/rich-text-editor-unity#selection) · [Demo](https://unity.lightside.media/en/unitext/demo#chat/question) |
| **World-space interaction**. Route pointer hits to text in the scene through the camera handling that view. | [`UniTextWorld`](https://unity.lightside.media/unitext/docs/api/UniTextWorld) | [Guide](https://unity.lightside.media/unitext/solutions/world-space-text-unity) |

## Editing and clipboard

Build a text editor, from a one-line field to formatted, undoable text.

| Task | API | Example |
| --- | --- | --- |
| **Rich text editor**. Keep the document editable while applying formatting to a selection. | [`UniTextEditable`](https://unity.lightside.media/unitext/docs/api/UniTextEditable) | [C#](UniTextRecipes.cs#L101-L105) · [Guide](https://unity.lightside.media/unitext/solutions/rich-text-editor-unity#editor) · [Demo](https://unity.lightside.media/en/unitext/demo#forms/profile) |
| **Undo and redo**. Restore content and selection through the field’s editing history. | [`UniTextEditable`](https://unity.lightside.media/unitext/docs/api/UniTextEditable) | [Guide](https://unity.lightside.media/unitext/solutions/rich-text-editor-unity) · [Demo](https://unity.lightside.media/en/unitext/demo#forms/profile) |
| **Plain and formatted paste**. Offer paste without formatting as an explicit action alongside normal paste. | [`UniTextClipboard`](https://unity.lightside.media/unitext/docs/api/UniTextClipboard) | [C#](UniTextRecipes.cs#L106-L110) · [Guide](https://unity.lightside.media/unitext/solutions/rich-text-editor-unity#clipboard) |
| **Chat composer**. Submit a message with a key binding without losing a deliberate line break. | [`SubmitKeyBehavior`](https://unity.lightside.media/unitext/docs/api/SubmitKeyBehavior) | [C#](UniTextRecipes.cs#L111-L119) · [Guide](https://unity.lightside.media/unitext/solutions/chat-input-unity#composer) · [Demo](https://unity.lightside.media/en/unitext/demo#chat/question) |
| **Editable fields**. Choose the editing behavior for a profile, a checkout form or a chat field. Test keyboard focus on the target device. | [`UniTextEditable`](https://unity.lightside.media/unitext/docs/api/UniTextEditable) | [Guide](https://unity.lightside.media/unitext/solutions/input-field-unity) · [Demo](https://unity.lightside.media/en/unitext/demo#forms/profile) |
| **Japanese and Chinese IME**. Separate underlined composition, committed text and submission in a name field. | [`UniTextEditable`](https://unity.lightside.media/unitext/docs/api/UniTextEditable) | [Guide](https://unity.lightside.media/unitext/solutions/japanese-chinese-ime-unity) · [Demo](https://unity.lightside.media/en/unitext/demo#forms/signup) |
| **Mobile keyboard**. Keep the caret visible when the native keyboard overlaps the bottom of the screen. | [`KeyboardAvoidanceBehavior`](https://unity.lightside.media/unitext/docs/api/KeyboardAvoidanceBehavior) | [C#](UniTextRecipes.cs#L120-L123) · [Guide](https://unity.lightside.media/unitext/solutions/chat-input-unity#keyboard) · [Demo](https://unity.lightside.media/en/unitext/demo#forms/signup) |

## Forms and validation

Apply input policy separately from how an entry looks.

| Task | API | Example |
| --- | --- | --- |
| **Password fields**. Mask display text while keeping a separate reveal control and appropriate keyboard behavior. | [`PasswordBehavior`](https://unity.lightside.media/unitext/docs/api/PasswordBehavior) | [C#](UniTextRecipes.cs#L124-L128) · [Guide](https://unity.lightside.media/unitext/solutions/validate-input-unity#password) · [Demo](https://unity.lightside.media/en/unitext/demo#forms/signup) |
| **Email validation**. Tell an incomplete address apart from a prohibited input character. | [`AutoValidateBehavior`](https://unity.lightside.media/unitext/docs/api/AutoValidateBehavior) | [C#](UniTextRecipes.cs#L129-L135) · [Guide](https://unity.lightside.media/unitext/solutions/validate-input-unity#validate) · [Demo](https://unity.lightside.media/en/unitext/demo#forms/signup) |
| **Grapheme limits**. Limit a display name by user-perceived characters and show the remaining allowance. | [`LengthLimitBehavior`](https://unity.lightside.media/unitext/docs/api/LengthLimitBehavior) | [C#](UniTextRecipes.cs#L142-L146) · [Guide](https://unity.lightside.media/unitext/solutions/validate-input-unity#counter) · [Demo](https://unity.lightside.media/en/unitext/demo#forms/profile) |
| **Input masks**. Guide structured input with a mask and test editing in the middle of a value. | [`InputMaskBehavior`](https://unity.lightside.media/unitext/docs/api/InputMaskBehavior) | [C#](UniTextRecipes.cs#L136-L141) · [Guide](https://unity.lightside.media/unitext/solutions/validate-input-unity#mask) · [Demo](https://unity.lightside.media/en/unitext/demo#forms/checkout) |
| **Integer and decimal fields**. Restrict typed characters before validating the complete value against your game rules. | [`IntegerFilter`](https://unity.lightside.media/unitext/docs/api/IntegerFilter) | [Guide](https://unity.lightside.media/unitext/solutions/validate-input-unity) · [Demo](https://unity.lightside.media/en/unitext/demo#forms/checkout) |

## Mathematics and structured text

Use mathematical layout and annotations inside normal UI text.

| Task | API | Example |
| --- | --- | --- |
| **LaTeX formulas**. Set inline and display math with a dedicated OpenType MATH font. | [`MathModifier`](https://unity.lightside.media/unitext/docs/api/MathModifier) | [Guide](https://unity.lightside.media/unitext/solutions/latex-math-unity) · [Demo](https://unity.lightside.media/en/unitext/demo#document/formulas) |
| **Matrices and equations**. Stack expressions in rows and columns using the supported math syntax. | [`MathParseRule`](https://unity.lightside.media/unitext/docs/api/MathParseRule) | [Guide](https://unity.lightside.media/unitext/solutions/latex-math-unity) · [Demo](https://unity.lightside.media/en/unitext/demo#document/formulas) |
| **Chemical equations**. Use chemical notation for molecular formulas and reactions inside a lesson. | [`MathModifier`](https://unity.lightside.media/unitext/docs/api/MathModifier) | [C#](UniTextRecipes.cs#L147-L150) · [Guide](https://unity.lightside.media/unitext/solutions/latex-math-unity#chemistry) · [Demo](https://unity.lightside.media/en/unitext/demo#document/formulas) |
| **Ruby and furigana**. Attach small pronunciation guides to a run of base text. | [`RubyModifier`](https://unity.lightside.media/unitext/docs/api/RubyModifier) | [C#](UniTextRecipes.cs#L151-L155) · [Guide](https://unity.lightside.media/unitext/solutions/furigana-unity#ruby) |
| **Tables**. Align columns of numbers and text inside a document with table markup. | [`TableModifier`](https://unity.lightside.media/unitext/docs/api/TableModifier) | [Guide](https://unity.lightside.media/unitext/solutions/markdown-text-unity) · [Demo](https://unity.lightside.media/en/unitext/demo#document/tables) |

## Documents and accessibility

Work with longer content and adapt text to the reader.

| Task | API | Example |
| --- | --- | --- |
| **Markdown**. Display a formatted article with headings, links, emphasis and lists. | [`MarkdownWrapRule`](https://unity.lightside.media/unitext/docs/api/MarkdownWrapRule) | [Guide](https://unity.lightside.media/unitext/solutions/markdown-text-unity) · [Demo](https://unity.lightside.media/en/unitext/demo#document/article) |
| **Virtualized documents**. Keep a window of paragraphs laid out while scrolling through a much longer source. | [`UniTextDocumentView`](https://unity.lightside.media/unitext/docs/api/UniTextDocumentView) | [C#](UniTextRecipes.cs#L156-L160) · [Guide](https://unity.lightside.media/unitext/solutions/large-text-documents-unity#large) · [Demo](https://unity.lightside.media/en/unitext/demo#document/huge) |
| **File-backed sources**. Open UTF-8 text from a file and make one owner responsible for its lifetime. | [`FileTextSource`](https://unity.lightside.media/unitext/docs/api/FileTextSource) | [Guide](https://unity.lightside.media/unitext/solutions/large-text-documents-unity) · [Demo](https://unity.lightside.media/en/unitext/demo#document/huge) |
| **Screen readers**. Inspect semantic nodes and declared actions in logical reading order. | [`UniTextSemantics`](https://unity.lightside.media/unitext/docs/api/UniTextSemantics) | [C#](UniTextRecipes.cs#L161-L166) · [Guide](https://unity.lightside.media/unitext/solutions/accessible-text-unity#semantics) |
| **Text scaling**. Follow the system text scale and allow controls to grow when a reader increases the size. | [`UniTextBase`](https://unity.lightside.media/unitext/docs/api/UniTextBase) | [Guide](https://unity.lightside.media/unitext/solutions/accessible-text-unity) |

## 3D and surfaces

Choose real geometry or projected lettering for a world-space object.

| Task | API | Example |
| --- | --- | --- |
| **Solid 3D lettering**. Extrude live glyph outlines and change the string at runtime. | [`UniText3D`](https://unity.lightside.media/unitext/docs/api/UniText3D) | [Guide](https://unity.lightside.media/unitext/solutions/3d-text-unity) · [Demo](https://unity.lightside.media/en/unitext/demo#solid/candy) |
| **Bevels and edges**. Shape a front bevel while controlling the depth of the extrusion separately. | [`Text3DBevel`](https://unity.lightside.media/unitext/docs/api/Text3DBevel) | [C#](UniTextRecipes.cs#L168-L175) · [Guide](https://unity.lightside.media/unitext/solutions/3d-text-unity#bevel) · [Demo](https://unity.lightside.media/en/unitext/demo#solid/gold) |
| **Per-surface materials**. Assign distinct appearances to a face, bevel and side wall. | [`Surface3DModifier`](https://unity.lightside.media/unitext/docs/api/Surface3DModifier) | [Guide](https://unity.lightside.media/unitext/solutions/3d-text-unity) · [Demo](https://unity.lightside.media/en/unitext/demo#solid/chrome) |
| **Bent and deformed 3D type**. Bend a solid sign while preserving its depth. | [`Deform3DModifier`](https://unity.lightside.media/unitext/docs/api/Deform3DModifier) | [C#](UniTextRecipes.cs#L178-L184) · [Guide](https://unity.lightside.media/unitext/solutions/curved-text-unity#bend) · [Demo](https://unity.lightside.media/en/unitext/demo#solid/comic) |
| **Per-letter objects**. Anchor prefabs to letters, or keep an attachment on a surface while the word changes. | [`Attach3DModifier`](https://unity.lightside.media/unitext/docs/api/Attach3DModifier) | [C#](UniTextRecipes.cs#L187-L193) · [Guide](https://unity.lightside.media/unitext/solutions/3d-text-unity#attach) |
| **Bake and export**. Choose between editable runtime geometry and a fixed mesh for an unchanging prop. | [`UniText3D`](https://unity.lightside.media/unitext/docs/api/UniText3D) | [C#](UniTextRecipes.cs#L196-L201) · [Guide](https://unity.lightside.media/unitext/solutions/3d-text-unity#bake) |
| **Text decals**. Project a label onto a surface and shade embossed or engraved details on supported pipelines. | [`UniTextDecal`](https://unity.lightside.media/unitext/docs/api/UniTextDecal) | [Guide](https://unity.lightside.media/unitext/solutions/text-decals-unity) |

## Build and runtime

Diagnose redraws, memory pressure and player-only issues.

| Task | API | Example |
| --- | --- | --- |
| **Runtime text updates**. Use a builder or span for changing values and separate string construction from layout work. | [`UniTextBase`](https://unity.lightside.media/unitext/docs/api/UniTextBase) | [C#](UniTextRecipes.cs#L203-L208) · [Guide](https://unity.lightside.media/unitext/solutions/textmeshpro-performance#updates) |
| **Invalidation and CPU spikes**. Inspect what triggered a layout or mesh change before optimizing a busy screen. | [`UniTextBase`](https://unity.lightside.media/unitext/docs/api/UniTextBase) | [Guide](https://unity.lightside.media/unitext/solutions/textmeshpro-performance) |
| **Player build size**. Compare stripping settings and optional modules on an actual target build. | [`UniTextFont`](https://unity.lightside.media/unitext/docs/api/UniTextFont) | [Guide](https://unity.lightside.media/unitext/solutions/cjk-fonts-build-size-unity) |
| **Font memory**. Separate mapped font files, glyph atlas memory and managed allocations. | [`UniTextFont`](https://unity.lightside.media/unitext/docs/api/UniTextFont) | [Guide](https://unity.lightside.media/unitext/solutions/cjk-fonts-build-size-unity) |
| **Inspect a text run**. Check the active modifiers and ranges before changing the source text. | [`ModifierRange`](https://unity.lightside.media/unitext/docs/api/ModifierRange) | [Guide](https://unity.lightside.media/unitext/solutions/custom-text-effects-unity) |

## Browser showcase

Select a variant to open it directly. In the demo, use the markup or setup panel to inspect the scene.

### Mix scripts

Replace a word with your own name. Look at the baseline and the direction of numbers inside the line.

[mixed](https://unity.lightside.media/en/unitext/demo#languages/mixed) · [arabic](https://unity.lightside.media/en/unitext/demo#languages/arabic) · [hebrew](https://unity.lightside.media/en/unitext/demo#languages/hebrew) · [hindi](https://unity.lightside.media/en/unitext/demo#languages/hindi) · [thai](https://unity.lightside.media/en/unitext/demo#languages/thai) · [chinese](https://unity.lightside.media/en/unitext/demo#languages/chinese) · [japanese](https://unity.lightside.media/en/unitext/demo#languages/japanese) · [georgian](https://unity.lightside.media/en/unitext/demo#languages/georgian) · [emoji](https://unity.lightside.media/en/unitext/demo#languages/emoji)

### Style one label

Switch between gold and neon. The scene supplies the tag definitions through its preset. A bare tag alone will not reproduce the material.

[gold](https://unity.lightside.media/en/unitext/demo#style/gold) · [fire](https://unity.lightside.media/en/unitext/demo#style/fire) · [neon](https://unity.lightside.media/en/unitext/demo#style/neon) · [candy](https://unity.lightside.media/en/unitext/demo#style/candy) · [ice](https://unity.lightside.media/en/unitext/demo#style/ice) · [rainbow](https://unity.lightside.media/en/unitext/demo#style/rainbow) · [sticker](https://unity.lightside.media/en/unitext/demo#style/sticker) · [layers](https://unity.lightside.media/en/unitext/demo#style/layers) · [toxic](https://unity.lightside.media/en/unitext/demo#style/toxic)

### Animate a range

Change the motion, then type a short word. Inspect the markup and compare it with the C# example.

[wave](https://unity.lightside.media/en/unitext/demo#motion/wave) · [bounce](https://unity.lightside.media/en/unitext/demo#motion/bounce) · [wobble](https://unity.lightside.media/en/unitext/demo#motion/wobble) · [shake](https://unity.lightside.media/en/unitext/demo#motion/shake) · [glitch](https://unity.lightside.media/en/unitext/demo#motion/glitch) · [pulse](https://unity.lightside.media/en/unitext/demo#motion/pulse) · [float](https://unity.lightside.media/en/unitext/demo#motion/float) · [pendulum](https://unity.lightside.media/en/unitext/demo#motion/pendulum) · [spin](https://unity.lightside.media/en/unitext/demo#motion/spin) · [marquee](https://unity.lightside.media/en/unitext/demo#motion/marquee)

### Control dialogue timing

Compare a typewriter reveal with a spiral entrance. The source string can stay intact while the front advances.

[typewriter](https://unity.lightside.media/en/unitext/demo#reveal/typewriter) · [fade](https://unity.lightside.media/en/unitext/demo#reveal/fade) · [pop](https://unity.lightside.media/en/unitext/demo#reveal/pop) · [drop](https://unity.lightside.media/en/unitext/demo#reveal/drop) · [spin](https://unity.lightside.media/en/unitext/demo#reveal/spin) · [spiral](https://unity.lightside.media/en/unitext/demo#reveal/spiral) · [rain](https://unity.lightside.media/en/unitext/demo#reveal/rain) · [domino](https://unity.lightside.media/en/unitext/demo#reveal/domino) · [swing](https://unity.lightside.media/en/unitext/demo#reveal/swing) · [flip](https://unity.lightside.media/en/unitext/demo#reveal/flip) · [burst](https://unity.lightside.media/en/unitext/demo#reveal/burst) · [glitch](https://unity.lightside.media/en/unitext/demo#reveal/glitch)

### Inspect a typeface

Compare a variable axis with a feature switch. Each example needs a font that implements that particular capability.

[variable](https://unity.lightside.media/en/unitext/demo#typography/variable) · [features](https://unity.lightside.media/en/unitext/demo#typography/features) · [case](https://unity.lightside.media/en/unitext/demo#typography/case) · [spacing](https://unity.lightside.media/en/unitext/demo#typography/spacing)

### Adjust line breaks

Compare a fitted label with a balanced heading. The first changes the fit, the second redistributes the line breaks.

[balance](https://unity.lightside.media/en/unitext/demo#layout/balance) · [fit](https://unity.lightside.media/en/unitext/demo#layout/fit) · [ellipsis](https://unity.lightside.media/en/unitext/demo#layout/ellipsis) · [curve](https://unity.lightside.media/en/unitext/demo#layout/curve) · [lists](https://unity.lightside.media/en/unitext/demo#layout/lists)

### Inspect a message

Choose an Arabic message, a mention or an emoji. Inspect its display before wiring your own submission handler.

[question](https://unity.lightside.media/en/unitext/demo#chat/question) · [arabic](https://unity.lightside.media/en/unitext/demo#chat/arabic) · [mention](https://unity.lightside.media/en/unitext/demo#chat/mention) · [emoji](https://unity.lightside.media/en/unitext/demo#chat/emoji)

### Edit a field

Focus an input, change its text and move to another field. Compare the edit with what happens on submission.

[signup](https://unity.lightside.media/en/unitext/demo#forms/signup) · [checkout](https://unity.lightside.media/en/unitext/demo#forms/checkout) · [profile](https://unity.lightside.media/en/unitext/demo#forms/profile)

### Embed inline media

Compare the order example with input prompts. Inspect how each object reserves space on the line.

[order](https://unity.lightside.media/en/unitext/demo#media/order) · [prompts](https://unity.lightside.media/en/unitext/demo#media/prompts)

### Explore document structure

Switch between an article, formulas and tables. Scroll the large document to inspect its windowed view.

[article](https://unity.lightside.media/en/unitext/demo#document/article) · [formulas](https://unity.lightside.media/en/unitext/demo#document/formulas) · [tables](https://unity.lightside.media/en/unitext/demo#document/tables) · [huge](https://unity.lightside.media/en/unitext/demo#document/huge)

### Inspect real depth

Change the word and the material. Look at where each front face meets a side wall. The 3D module is required in your project.

[candy](https://unity.lightside.media/en/unitext/demo#solid/candy) · [gold](https://unity.lightside.media/en/unitext/demo#solid/gold) · [chrome](https://unity.lightside.media/en/unitext/demo#solid/chrome) · [neon](https://unity.lightside.media/en/unitext/demo#solid/neon) · [comic](https://unity.lightside.media/en/unitext/demo#solid/comic)

### Check pixel alignment

Compare the same letters at three sizes. Then switch on motion and look at the edges as each glyph moves.

[large](https://unity.lightside.media/en/unitext/demo#pixel/large) · [medium](https://unity.lightside.media/en/unitext/demo#pixel/medium) · [small](https://unity.lightside.media/en/unitext/demo#pixel/small) · [wave](https://unity.lightside.media/en/unitext/demo#pixel/wave) · [bounce](https://unity.lightside.media/en/unitext/demo#pixel/bounce)

Generated by [sync_reference.py](../sync_reference.py). Update the site data first, then regenerate this directory.
