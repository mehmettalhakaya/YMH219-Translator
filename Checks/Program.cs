using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Translator.Core;

namespace Translator.Checks
{
    internal static class Program
    {
        private static readonly List<string> Passed = new List<string>();
        private static TranslationRequest Request() { return new TranslationRequest("Hello world", "en", "tr"); }
        private static int Main(string[] args)
        {
            try { Run(args).GetAwaiter().GetResult(); return 0; }
            catch (Exception error) { Console.Error.WriteLine(error); return 1; }
        }
        private static async Task Run(string[] args)
        {
            Check("Boş metin reddediliyor", () => Throws<ArgumentException>(() => new TranslationRequest("  ", "en", "tr")));
            Check("Aynı dil reddediliyor", () => Throws<ArgumentException>(() => new TranslationRequest("hi", "en", "en")));
            Check("Bilinmeyen dil reddediliyor", () => Throws<ArgumentException>(() => new TranslationRequest("hi", "xx", "tr")));
            Check("500 ASCII bayt kabul ediliyor", () => Assert(new TranslationRequest(new string('a', 500), "en", "tr").Text.Length == 500));
            Check("Çok baytlı UTF-8 sınırı uygulanıyor", () => Throws<ArgumentException>(() => new TranslationRequest(new string('ğ', 251), "tr", "en")));
            Check("Geçersiz Unicode reddediliyor", () => Throws<ArgumentException>(() => new TranslationRequest("\ud800", "tr", "en")));
            await CheckAsync("Türkçe JSON yanıtı çözümleniyor", async () => Assert((await Reply("{\"responseStatus\":200,\"responseData\":{\"translatedText\":\"Merhaba dünya\"}}" )).Text == "Merhaba dünya"));
            await CheckAsync("HTML karakterleri bir kez çözülüyor", async () => Assert((await Reply("{\"responseStatus\":\"200\",\"responseData\":{\"translatedText\":\"A &amp; B &lt; C\"}}" )).Text == "A & B < C"));
            await CheckAsync("Unicode, soru işareti ve dil çifti URL kodlanıyor", async () =>
            {
                using (var service = new CeviriServisi(new Handler((r, t) =>
                {
                    string q = r.RequestUri.Query;
                    Assert(r.RequestUri.Scheme == "https" && q.Contains("%26") && q.Contains("%3F") && q.Contains("en%7Ctr"));
                    Assert(!q.Contains("&key=") && !q.Contains("&de="));
                    return Task.FromResult(Json("{\"responseStatus\":200,\"responseData\":{\"translatedText\":\"tamam\"}}"));
                }), TimeSpan.FromSeconds(2)))
                    await service.TranslateAsync(new TranslationRequest("a&b? ğ", "en", "tr"), CancellationToken.None);
            });
            await ExpectError("Bozuk JSON", "{", "geçersiz");
            await ExpectError("Yanlış JSON kökü", "[]", "biçimi");
            await ExpectError("Eksik durum alanı", "{}", "durum");
            await ExpectError("Eksik çeviri alanı", "{\"responseStatus\":200}", "bulunamadı");
            await ExpectError("Boş çeviri", "{\"responseStatus\":200,\"responseData\":{\"translatedText\":\" \"}}", "boş");
            await ExpectError("API kota bayrağı", "{\"quotaFinished\":true}", "sınır");
            await ExpectError("API durum kotası", "{\"responseStatus\":429}", "sınır");
            await ExpectError("Desteklenmeyen dil çifti yanıtı", "{\"responseStatus\":400}", "dil");
            await CheckAsync("HTTP 429 kotası", () => ThrowsAsync<TranslationException>(() => Reply("{}", (HttpStatusCode)429), "sınır"));
            await CheckAsync("HTTP 503 servis hatası", () => ThrowsAsync<TranslationException>(() => Reply("{}", HttpStatusCode.ServiceUnavailable), "503"));
            await CheckAsync("Aşırı büyük yanıt reddediliyor", () => ThrowsAsync<TranslationException>(() => Reply(new string('a', 131073)), "boyut"));
            await CheckAsync("Çevrimdışı bağlantı hatası açıklanıyor", async () =>
            {
                using (var service = new CeviriServisi(new Handler((r, t) => { throw new HttpRequestException("Simulated offline"); }), TimeSpan.FromSeconds(1)))
                    await ThrowsAsync<TranslationException>(() => service.TranslateAsync(Request(), CancellationToken.None), "İnternet");
            });
            await CheckAsync("Zaman aşımı kullanıcıya açıklanıyor", async () =>
            {
                using (var service = WaitingService(TimeSpan.FromMilliseconds(50)))
                    await ThrowsAsync<TranslationException>(() => service.TranslateAsync(Request(), CancellationToken.None), "zaman aşımı");
            });
            await CheckAsync("Kullanıcı iptali zaman aşımından ayrılıyor", async () =>
            {
                using (var service = WaitingService(TimeSpan.FromSeconds(3)))
                using (var cancellation = new CancellationTokenSource(50))
                    await ThrowsAsync<OperationCanceledException>(() => service.TranslateAsync(Request(), cancellation.Token));
            });
            await CheckAsync("Kapatılmış servis çağrısı reddediliyor", async () =>
            {
                var service = WaitingService(TimeSpan.FromSeconds(1)); service.Dispose();
                await ThrowsAsync<ObjectDisposedException>(() => service.TranslateAsync(Request(), CancellationToken.None));
            });
            Check("Geçmiş en son 50 kayıtla sınırlı", () =>
            {
                var history = new TranslationHistory();
                for (int i = 0; i < 53; i++) history.Add(new TranslationResult(Request(), "sonuç " + i));
                Assert(history.Snapshot.Count == 50 && history.Snapshot[0].Text == "sonuç 52" && history.Snapshot[49].Text == "sonuç 3");
            });
            Check("Geçmiş görüntüsü sonraki eklemelerden bağımsız", () =>
            {
                var history = new TranslationHistory();
                history.Add(new TranslationResult(Request(), "ilk")); var snapshot = history.Snapshot;
                history.Add(new TranslationResult(Request(), "ikinci")); Assert(snapshot.Count == 1 && snapshot[0].Text == "ilk");
            });
            Check("Boş geçmiş dosyaya yazılmıyor", () => Throws<InvalidOperationException>(() => new TranslationHistory().Save("unused.txt")));
            Check("UTF-8 geçmiş kaydı ve mevcut dosyayı yenileme", () =>
            {
                string path = Path.Combine(Path.GetTempPath(), "Translator-history-" + Guid.NewGuid().ToString("N") + ".txt");
                var history = new TranslationHistory();
                history.Add(new TranslationResult(Request(), "Merhaba dünya")); history.Save(path);
                Assert(File.ReadAllText(path, Encoding.UTF8).Contains("Merhaba dünya"));
                history.Add(new TranslationResult(Request(), "İkinci sonuç")); history.Save(path);
                Assert(File.ReadAllText(path, Encoding.UTF8).Contains("İkinci sonuç")); File.Delete(path);
            });
            if (args.Contains("--live"))
            {
                using (var live = new CeviriServisi())
                {
                    TranslationResult translated = await live.TranslateAsync(Request(), CancellationToken.None);
                    Assert(!string.IsNullOrWhiteSpace(translated.Text));
                    Console.WriteLine("CANLI API: " + translated.Text);
                }
            }
            string reportPath = args.FirstOrDefault(x => x != "--live");
            if (reportPath != null)
            {
                Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(reportPath)));
                File.WriteAllText(reportPath, "# Servis davranış kontrolleri\n\n" + Passed.Count + " kontrol geçti.\n\n" + string.Join("\n", Passed.Select(x => "- PASS: " + x)) +
                    "\n\nHata senaryoları kontrollü HttpMessageHandler ile internetten bağımsız üretilir. Canlı API denemesi `--live` ile ayrıca çalıştırılır. Sistem ağ ayarları değiştirilmez.\n", new UTF8Encoding(false));
            }
            Console.WriteLine(Passed.Count + " kontrol geçti.");
        }
        private static CeviriServisi WaitingService(TimeSpan timeout)
        {
            return new CeviriServisi(new Handler(async (r, t) => { await Task.Delay(Timeout.Infinite, t); return Json("{}"); }), timeout);
        }
        private static async Task ExpectError(string name, string json, string part)
        { await CheckAsync(name, () => ThrowsAsync<TranslationException>(() => Reply(json), part)); }
        private static async Task<TranslationResult> Reply(string json, HttpStatusCode code = HttpStatusCode.OK)
        {
            using (var service = new CeviriServisi(new Handler((r, t) => Task.FromResult(Json(json, code))), TimeSpan.FromSeconds(2)))
                return await service.TranslateAsync(Request(), CancellationToken.None);
        }
        private static HttpResponseMessage Json(string json, HttpStatusCode code = HttpStatusCode.OK)
        { return new HttpResponseMessage(code) { Content = new StringContent(json, Encoding.UTF8, "application/json") }; }
        private static void Check(string name, Action action) { action(); Passed.Add(name); Console.WriteLine("PASS " + name); }
        private static async Task CheckAsync(string name, Func<Task> action) { await action(); Passed.Add(name); Console.WriteLine("PASS " + name); }
        private static void Assert(bool value) { if (!value) throw new Exception("Kontrol başarısız."); }
        private static void Throws<T>(Action action) where T : Exception
        { try { action(); } catch (T) { return; } throw new Exception(typeof(T).Name + " bekleniyordu."); }
        private static async Task ThrowsAsync<T>(Func<Task> action, string message = null) where T : Exception
        {
            try { await action(); }
            catch (T error) { if (message != null) Assert(error.Message.Contains(message)); return; }
            throw new Exception(typeof(T).Name + " bekleniyordu.");
        }
        private sealed class Handler : HttpMessageHandler
        {
            private readonly Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> action;
            public Handler(Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> action) { this.action = action; }
            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken token) { return action(request, token); }
        }
    }
}
