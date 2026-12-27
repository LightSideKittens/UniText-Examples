using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace UniTextExamples
{
    static class ExamplesMenu
    {
        static void Open(string id)
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.Log("Stop Play mode before switching examples.");
                return;
            }
            var path = AssetDatabase.GUIDToAssetPath(id);
            if (string.IsNullOrEmpty(path)) Debug.LogError("Missing example scene. Include its .meta file.");
            else if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                EditorSceneManager.OpenScene(path);
        }

        [MenuItem("Tools/UniText Examples/Text Animation", false, 1)]
        static void TextAnimation() => Open("f0a401a2a5f862748819a744d6721469");

        [MenuItem("Tools/UniText Examples/Custom Tags", false, 2)]
        static void CustomTags() => Open("f358103c744c57841801b1134cb69646");

        [MenuItem("Tools/UniText Examples/Paint Layers", false, 3)]
        static void PaintLayers() => Open("f9569d9f4d8a5c31baeaebdd9cb1fe91");

        [MenuItem("Tools/UniText Examples/Variable Font", false, 4)]
        static void VariableFont() => Open("82c8fafd132058239faeb203b77c7ce3");

        [MenuItem("Tools/UniText Examples/Curved Text", false, 5)]
        static void CurvedText() => Open("34257ce12fc75b629d0443775fb6b364");

        [MenuItem("Tools/UniText Examples/Writing Systems", false, 6)]
        static void WritingSystems() => Open("e201a999f6325110b43d42857d0004de");

        [MenuItem("Tools/UniText Examples/Emoji Editing", false, 7)]
        static void EmojiEditing() => Open("482c8072f9f25f0e91566a076dd5f07d");

        [MenuItem("Tools/UniText Examples/Formulas", false, 8)]
        static void Formulas() => Open("c3582cee942b5c84bc5097c1765cd3f0");

        [MenuItem("Tools/UniText Examples/Composition", false, 9)]
        static void Composition() => Open("bc837a9e51b16a2449f46faa787f734e");

        [MenuItem("Tools/UniText Examples/Rich Clipboard", false, 10)]
        static void RichClipboard() => Open("e37a36dd2b89527a8f6d313a7c762535");

        [MenuItem("Tools/UniText Examples/Media Paste", false, 11)]
        static void MediaPaste() => Open("43af4d2f98c958c4b0e300cb34e8550a");

        [MenuItem("Tools/UniText Examples/Text Decals", false, 12)]
        static void TextDecals() => Open("7cf28d7b2e3f5e729b9bd81a64200025");

        [MenuItem("Tools/UniText Examples/Solid Text", false, 13)]
        static void SolidText() => Open("970dffb1f985568d887a50a9b2b469a7");
    }
}
