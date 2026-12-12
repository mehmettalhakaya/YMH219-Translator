using System;
using System.Text;

namespace Translator.Core
{
    public sealed class TranslationRequest
    {
        public const int MaximumUtf8Bytes = 500;
        public string Text { get; private set; }
        public Language Source { get; private set; }
        public Language Target { get; private set; }
        public TranslationRequest(string text, string sourceCode, string targetCode)
        {
            if (string.IsNullOrWhiteSpace(text)) throw new ArgumentException("Çevirmek için bir metin yazın.");
            Text = text.Trim();
            Source = Language.FromCode(sourceCode);
            Target = Language.FromCode(targetCode);
            if (Source.Code == Target.Code) throw new ArgumentException("Kaynak ve hedef diller farklı olmalıdır.");
            if (new UTF8Encoding(false, true).GetByteCount(Text) > MaximumUtf8Bytes)
                throw new ArgumentException("Metin UTF-8 olarak en fazla 500 bayt olabilir. Metni kısaltın.");
        }
    }
}
