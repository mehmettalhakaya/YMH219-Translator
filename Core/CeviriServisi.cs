using System;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace Translator.Core
{
    // HttpClient uygulama ömrü boyunca yeniden kullanılır. Anahtar veya e-posta gönderilmez.
    public sealed class CeviriServisi : ITranslationService
    {
        private readonly HttpClient client;
        private readonly TimeSpan timeout;
        private bool disposed;

        public CeviriServisi() : this(new HttpClientHandler(), TimeSpan.FromSeconds(25)) { }
        public CeviriServisi(HttpMessageHandler handler, TimeSpan timeout)
        {
            if (handler == null) throw new ArgumentNullException(nameof(handler));
            if (timeout <= TimeSpan.Zero) throw new ArgumentOutOfRangeException(nameof(timeout));
            this.timeout = timeout;
            client = new HttpClient(handler, true) { Timeout = Timeout.InfiniteTimeSpan };
            client.DefaultRequestHeaders.UserAgent.ParseAdd("MTK-Translator/1.0");
        }

        public async Task<TranslationResult> TranslateAsync(TranslationRequest request, CancellationToken cancellationToken)
        {
            if (disposed) throw new ObjectDisposedException(nameof(CeviriServisi));
            if (request == null) throw new ArgumentNullException(nameof(request));
            string url = "https://api.mymemory.translated.net/get?q=" + Uri.EscapeDataString(request.Text) +
                "&langpair=" + Uri.EscapeDataString(request.Source.Code + "|" + request.Target.Code);
            using (var deadline = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken))
            {
                deadline.CancelAfter(timeout);
                try
                {
                    using (var response = await client.GetAsync(url, HttpCompletionOption.ResponseHeadersRead, deadline.Token).ConfigureAwait(false))
                    {
                        if ((int)response.StatusCode == 429) throw QuotaError();
                        if (!response.IsSuccessStatusCode)
                            throw new TranslationException("Çeviri servisi şu anda yanıt veremiyor (HTTP " + (int)response.StatusCode + "). Daha sonra tekrar deneyin.");
                        string json = await ReadLimitedAsync(response, deadline.Token).ConfigureAwait(false);
                        deadline.Token.ThrowIfCancellationRequested();
                        return new TranslationResult(request, ParseResponse(json));
                    }
                }
                catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
                { throw new TranslationException("Çeviri isteği zaman aşımına uğradı. Bağlantınızı kontrol edip tekrar deneyin."); }
                catch (HttpRequestException error)
                { throw new TranslationException("Çeviri servisine bağlanılamadı. İnternet bağlantınızı kontrol edin.", error); }
                catch (IOException error)
                { throw new TranslationException("Yanıt alınırken bağlantı kesildi. İnternet bağlantınızı kontrol edin.", error); }
                catch (JsonException error)
                { throw new TranslationException("Çeviri servisinden geçersiz bir yanıt geldi. Daha sonra tekrar deneyin.", error); }
            }
        }

        private static async Task<string> ReadLimitedAsync(HttpResponseMessage response, CancellationToken token)
        {
            const int maximumBytes = 131072;
            if (response.Content == null) throw new TranslationException("Çeviri servisi boş yanıt döndürdü.");
            if (response.Content.Headers.ContentLength > maximumBytes) throw new TranslationException("Servis yanıtı beklenen boyutu aşıyor.");
            using (Stream stream = await response.Content.ReadAsStreamAsync().ConfigureAwait(false))
            using (var memory = new MemoryStream())
            {
                var buffer = new byte[4096];
                int count;
                while ((count = await stream.ReadAsync(buffer, 0, buffer.Length, token).ConfigureAwait(false)) > 0)
                {
                    if (memory.Length + count > maximumBytes) throw new TranslationException("Servis yanıtı beklenen boyutu aşıyor.");
                    memory.Write(buffer, 0, count);
                }
                return Encoding.UTF8.GetString(memory.ToArray());
            }
        }

        private static string ParseResponse(string json)
        {
            using (JsonDocument document = JsonDocument.Parse(json, new JsonDocumentOptions { MaxDepth = 16 }))
            {
                JsonElement root = document.RootElement;
                if (root.ValueKind != JsonValueKind.Object) throw new TranslationException("Çeviri servisinin yanıt biçimi tanınmıyor.");
                if (root.TryGetProperty("quotaFinished", out JsonElement quota) && quota.ValueKind == JsonValueKind.True) throw QuotaError();
                if (!root.TryGetProperty("responseStatus", out JsonElement status) ||
                    !int.TryParse(status.ToString(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int code))
                    throw new TranslationException("Çeviri servisinin durum bilgisi eksik.");
                if (code == 429 || code == 403) throw QuotaError();
                if (code != 200) throw new TranslationException("Servis bu metni veya dil çiftini çeviremedi (kod " + code + "). Metni ve dilleri kontrol edin.");
                if (!root.TryGetProperty("responseData", out JsonElement data) || data.ValueKind != JsonValueKind.Object ||
                    !data.TryGetProperty("translatedText", out JsonElement value) || value.ValueKind != JsonValueKind.String)
                    throw new TranslationException("Servis yanıtında çeviri metni bulunamadı.");
                string text = WebUtility.HtmlDecode(value.GetString());
                if (string.IsNullOrWhiteSpace(text)) throw new TranslationException("Çeviri servisi boş bir çeviri döndürdü.");
                return text;
            }
        }

        private static TranslationException QuotaError()
        { return new TranslationException("MyMemory kullanım sınırına ulaşıldı. Daha sonra tekrar deneyin."); }
        public void Dispose() { if (disposed) return; disposed = true; client.Dispose(); }
    }
}
