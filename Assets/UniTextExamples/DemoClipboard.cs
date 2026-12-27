using System.Collections.Generic;
using System.Threading.Tasks;
using LightSide;

namespace UniTextExamples
{
    internal sealed class DemoClipboard : IMediaClipboardProvider
    {
        readonly Dictionary<ClipboardFormat, ClipboardItem> slots = new();
        readonly Dictionary<string, byte[]> files = new();
        void Clear()
        {
            slots.Clear();
            files.Clear();
        }

        public void SetItems(IReadOnlyList<ClipboardItem> values)
        {
            Clear();
            foreach (var item in values) slots[item.Format] = item;
        }

        public void SetFile(string name, byte[] bytes)
        {
            Clear();
            files[name] = bytes;
        }

        // The package clipboard is shared. Swap only around a synchronous operation.
        public void Use(System.Action operation)
        {
            var previous = UniTextClipboard.Provider;
            try
            {
                UniTextClipboard.Provider = this;
                operation();
            }
            finally { UniTextClipboard.Provider = previous; }
        }

        public bool HasFormat(ClipboardFormat format) => slots.ContainsKey(format);
        public bool HasContent() => slots.Count != 0 || HasFiles();
        public string GetText(ClipboardFormat format) => slots.TryGetValue(format, out var x) ? x.Text : null;
        public bool TryGetText(ClipboardFormat format, out string v)
        {
            v = GetText(format);
            return v != null;
        }

        public byte[] GetData(ClipboardFormat format) => slots.TryGetValue(format, out var x) ? x.Data : null;
        public bool HasFiles() => files.Count > 0;
        public string[] GetFiles() => new List<string>(files.Keys).ToArray();
        public byte[] ReadFile(string item) => files.TryGetValue(item, out var bytes) ? bytes : null;
        public Task<byte[]> ReadFileAsync(string item) => Task.FromResult(ReadFile(item));
        public IReadOnlyList<ClipboardFormat> GetAvailableFormats() => new List<ClipboardFormat>(slots.Keys);
    }
}
