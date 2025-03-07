namespace Light.Easy.Fibre.BusinessLogic.Translation
{
    using Newtonsoft.Json;
    using System.Text;
    using System.Text.RegularExpressions;

    public static class Translator
    {
        private static object lockTranslations = new object();
        private static List<TranslationDefinition> translations;

        private static List<TranslationDefinition> Translations
        {
            get
            {
                if (translations == null)
                {
                    lock (lockTranslations)
                    {
                        if (translations == null)
                        {
                            ThreadUnsafeLoadTranslations();
                        }
                    }
                }

                return translations;
            }
        }

        private static void ThreadUnsafeLoadTranslations()
        {
            translations = new List<TranslationDefinition>();

            try
            {
                var json = File.ReadAllText(StaticResourcesShim.TranslationsJson);

                var data = JsonConvert.DeserializeObject<TranslationDefinitions>(json);

                translations = data.Translations;
            }
            catch (Exception ex) //Drop the exception, better to not have any translations
            { }
        }

        public static string TryTranslate(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return string.Empty;
            }

            foreach (var translation in Translations)
            {
                var keyPhrases = translation.KeyPhrases;
                var keyPhrasesCount = keyPhrases.Length;

                var isMatch = true;

                for (var i = 0; i < keyPhrasesCount; i++)
                {
                    var keyPhrase = keyPhrases[i];

                    if (!text.Contains(keyPhrase, StringComparison.OrdinalIgnoreCase))
                    {
                        isMatch = false;
                        break;
                    }
                }

                if (isMatch)
                {
                    StringBuilder sb = new StringBuilder(text);
                    var translatedPhrases = translation.TranslatedPhrases;
                    var lastTranslatedPhraseIndex = translatedPhrases.Length - 1;

                    for (var i = 0; i < keyPhrasesCount; i++)
                    {
                        //Small failsafe.
                        if (i > lastTranslatedPhraseIndex)
                        {
                            break;
                        }

                        var keyPhrase = keyPhrases[i];

                        sb.Replace(keyPhrase, translatedPhrases[i]);
                    }

                    return sb.ToString();
                }
            }

            return text;
        }
    }
}
