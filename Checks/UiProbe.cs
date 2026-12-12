using System;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Translator.Core;

namespace Translator.Checks
{
    // Yalnız elle arayüz denemesi içindir; dağıtım paketine dahil edilmez.
    internal static class UiProbe
    {
        [STAThread]
        private static void Main(string[] args)
        {
            bool slow = args.Length == 1 && args[0] == "slow";
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            var service = new CeviriServisi(new ProbeHandler(slow), TimeSpan.FromSeconds(25));
            Application.Run(new Form1(service) { Text = slow ? "MTK Translator - İptal denemesi (simülasyon)" : "MTK Translator - Çevrimdışı hata denemesi (simülasyon)" });
        }
        private sealed class ProbeHandler : HttpMessageHandler
        {
            private readonly bool slow;
            public ProbeHandler(bool slow) { this.slow = slow; }
            protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken token)
            {
                await Task.Delay(slow ? 30000 : 1000, token);
                throw new HttpRequestException("Controlled offline UI check");
            }
        }
    }
}
