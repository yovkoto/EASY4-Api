namespace Light.Easy.Domain.Common.Utils
{
    using Newtonsoft.Json.Serialization;

    public class PascalCaseNamingStrategy : NamingStrategy
    {
        public PascalCaseNamingStrategy(bool processDictionaryKeys, bool overrideSpecifiedNames)
        {
            this.ProcessDictionaryKeys = processDictionaryKeys;
            this.OverrideSpecifiedNames = overrideSpecifiedNames;
        }

        public PascalCaseNamingStrategy(bool processDictionaryKeys, bool overrideSpecifiedNames, bool processExtensionDataNames)
            : this(processDictionaryKeys, overrideSpecifiedNames)
        {
            this.ProcessExtensionDataNames = processExtensionDataNames;
        }

        public PascalCaseNamingStrategy()
        {
        }

        protected override string ResolvePropertyName(string name)
        {
            return ToPascalCase(name);
        }

        private static string ToPascalCase(string s)
        {
            if (string.IsNullOrEmpty(s) || !char.IsUpper(s[0]))
            {
                return s;
            }

            char[] chars = s.ToCharArray();

            for (int i = 0; i < chars.Length; i++)
            {
                if (i == 0 && !char.IsUpper(chars[i]))
                {
                    chars[i] = ToUpper(chars[i]);
                    break;
                }
                else if (i == 0)
                {
                    break;
                }

                if (i == 1 && !char.IsUpper(chars[i]))
                {
                    break;
                }

                bool hasNext = i + 1 < chars.Length;
                if (i > 0 && hasNext && !char.IsUpper(chars[i + 1]))
                {
                    if (char.IsSeparator(chars[i + 1]))
                    {
                        chars[i] = ToLower(chars[i]);
                    }

                    break;
                }

                chars[i] = ToLower(chars[i]);
            }

            return new string(chars);
        }

        private static char ToLower(char c)
        {
            c = char.ToLowerInvariant(c);
            return c;
        }

        private static char ToUpper(char c)
        {
            c = char.ToUpperInvariant(c);
            return c;
        }
    }
}
