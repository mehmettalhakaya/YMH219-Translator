using System;
using System.Threading;
using System.Threading.Tasks;

namespace Translator.Core
{
    public sealed class TranslationResult
    {
        public TranslationRequest Request { get; private set; }
        public string Text { get; private set; }
        public DateTimeOffset CreatedAt { get; private set; }
        public TranslationResult(TranslationRequest request, string text)
        {
            Request = request ?? throw new ArgumentNullException(nameof(request));
            if (string.IsNullOrWhiteSpace(text)) throw new ArgumentException("Çeviri metni boş olamaz.");
            Text = text;
            CreatedAt = DateTimeOffset.Now;
        }
    }
    public interface ITranslationService : IDisposable
    {
        Task<TranslationResult> TranslateAsync(TranslationRequest request, CancellationToken cancellationToken);
    }
    public sealed class TranslationException : Exception
    {
        public TranslationException(string message, Exception inner = null) : base(message, inner) { }
    }
}
