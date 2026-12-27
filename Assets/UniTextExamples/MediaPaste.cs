using LightSide;
using UnityEngine;

namespace UniTextExamples
{
    public sealed class MediaPaste : Panel
    {
        [SerializeField] TextAsset imageBytes;
        [SerializeField] TextAsset videoBytes;
        readonly DemoClipboard memory = new DemoClipboard();
        UniTextEditable field;
        UniText status, video, note;
        Texture2D thumbnail;
        bool hasVideo, hasNote;

        void Start()
        {
            Begin("Media paste", "EDIT", Mint);
            var input = Label("", 30, 0, 0, 900, Paper);
            input.gameObject.AddComponent<UniTextSelectable>();
            field = input.gameObject.AddComponent<UniTextEditable>();
            field.MediaReceived += Receive;
            status = Label("Choose an attachment", 40, 0, 174, 1100, Paper, true);
            Surface("Preview", -268, -20, 470, 272, Slate);
            Label("PNG", 40, -268, -20, 400, Muted, true);
            Surface("Video", 266, 54, 484, 113, Slate);
            Surface("Document", 266, -94, 484, 113, Slate);
            video = Label("MP4", 31, 266, 54, 470, Muted);
            note = Label("Markdown", 31, 266, -94, 470, Muted);
            ActionButton("Image", -310, 268, () =>
            {
                memory.SetItems(new[] { new ClipboardItem(ClipboardFormat.Png, imageBytes.bytes) });
                memory.Use(field.Paste);
            });
            ActionButton("Video file", 0, 268, () => Attach("Wave.mp4", videoBytes.bytes));
            ActionButton("Document", 310, 268, () => Attach("Notes.md", System.Text.Encoding.UTF8.GetBytes("# UniText")));
        }

        void Attach(string name, byte[] bytes)
        {
            memory.SetFile(name, bytes);
            memory.Use(field.Paste);
        }

        void Receive(ref MediaContent content)
        {
            if (content.Has(ClipboardFormat.Png))
            {
                bool create = !thumbnail;
                if (create) thumbnail = new Texture2D(2, 2);
                if (!thumbnail.LoadImage(content.GetData(ClipboardFormat.Png))) return;
                if (create) Picture("Pasted PNG", thumbnail, -268, -20, 454, 255);
                content.Handled = true;
            }
            else if (content.HasFiles)
            {
                foreach (string name in content.GetFiles())
                {
                    // These names live only in our demo provider, not on the user's file system.
                    var bytes = memory.ReadFile(name);
                    if (bytes == null) continue;
                    bool clip = name.EndsWith(".mp4", System.StringComparison.OrdinalIgnoreCase);
                    var output = clip ? video : note;
                    output.Text = name + "    " + (bytes.Length >= 1024 ? bytes.Length / 1024 + " KB" : bytes.Length + " B");
                    output.color = clip ? Rose : Lime;
                    if (clip) hasVideo = true;
                    else hasNote = true;
                    content.Handled = true;
                }
            }
            int count = (thumbnail ? 1 : 0) + (hasVideo ? 1 : 0) + (hasNote ? 1 : 0);
            status.Text = count == 1 ? "1 attachment" : count + " attachments";
        }

        protected override void OnDestroy()
        {
            if (field) field.MediaReceived -= Receive;
            if (thumbnail) Destroy(thumbnail);
            base.OnDestroy();
        }
    }
}
