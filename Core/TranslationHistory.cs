using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Translator.Core
{
    // Yalnız oturum belleğinde tutulur; kullanıcı isterse dosyaya aktarır.
    public sealed class TranslationHistory
    {
        public const int Capacity = 50;
        private readonly List<TranslationResult> items = new List<TranslationResult>();
        public IReadOnlyList<TranslationResult> Snapshot { get { return Array.AsReadOnly(items.ToArray()); } }
        public void Add(TranslationResult result)
        {
            if (result == null) throw new ArgumentNullException(nameof(result));
            items.Insert(0, result);
            if (items.Count > Capacity) items.RemoveAt(items.Count - 1);
        }
        public void Save(string path)
        {
            if (items.Count == 0) throw new InvalidOperationException("Kaydedilecek çeviri geçmişi yok.");
            string full = Path.GetFullPath(path);
            string temporary = Path.Combine(Path.GetDirectoryName(full), "." + Guid.NewGuid().ToString("N") + ".tmp");
            var text = new StringBuilder("MTK Translator - Çeviri geçmişi\r\nServis: MyMemory\r\n\r\n");
            foreach (TranslationResult item in items)
            {
                text.AppendLine(item.CreatedAt.ToString("yyyy-MM-dd HH:mm:ss zzz"));
                text.AppendLine(item.Request.Source.Name + " → " + item.Request.Target.Name);
                text.AppendLine("Kaynak: " + item.Request.Text);
                text.AppendLine("Çeviri: " + item.Text);
                text.AppendLine(new string('-', 60));
            }
            try
            {
                File.WriteAllText(temporary, text.ToString(), new UTF8Encoding(false));
                if (File.Exists(full)) File.Replace(temporary, full, null); else File.Move(temporary, full);
            }
            finally
            {
                try { if (File.Exists(temporary)) File.Delete(temporary); }
                catch (IOException) { }
                catch (UnauthorizedAccessException) { }
            }
        }
    }
}
