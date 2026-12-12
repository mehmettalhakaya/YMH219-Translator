using System;
using System.Collections.Generic;
using System.Linq;

namespace Translator.Core
{
    public sealed class Language
    {
        public string Code { get; private set; }
        public string Name { get; private set; }
        private Language(string code, string name) { Code = code; Name = name; }
        public override string ToString() { return Name; }

        public static IReadOnlyList<Language> All { get; } = Array.AsReadOnly(new[]
        {
            new Language("tr", "Türkçe"), new Language("en", "İngilizce"),
            new Language("de", "Almanca"), new Language("fr", "Fransızca"),
            new Language("es", "İspanyolca"), new Language("it", "İtalyanca"),
            new Language("pt", "Portekizce"), new Language("nl", "Hollandaca"),
            new Language("ru", "Rusça"), new Language("ar", "Arapça"),
            new Language("ja", "Japonca"), new Language("ko", "Korece")
        });
        public static Language FromCode(string code)
        {
            return All.FirstOrDefault(x => x.Code == code) ?? throw new ArgumentException("Listeden geçerli bir dil seçin.");
        }
    }
}
