namespace Light.Easy.Fibre.BusinessLogic.ExcelProcessing.Common
{
    using System.Runtime.CompilerServices;
    using System.Text.RegularExpressions;

    public static class CommonRoutines
    {
        private const char MultixplexCharacter = '/';

        public const int RowTitleCellIndex = 0;

        private static readonly Regex excessIntervalsPruneRegex = new Regex(@" {2,}", RegexOptions.Compiled, TimeSpan.FromSeconds(10));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static string Normalize(string rawValue)
        {
            var result = string.Empty;

            if (!string.IsNullOrWhiteSpace(rawValue))
            {
                //Prune for stacked intervals (replace multiple intervals with a single one)
                var pruned = excessIntervalsPruneRegex.Replace(rawValue, " ");

                //Remove leading/trailing whitespace
                result = pruned.Trim();
            }

            return result;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool AreSimilar(string rawValue, string comparedToValue, bool normalizeComparedTo = false)
        {
            if (normalizeComparedTo)
            {
                comparedToValue = Normalize(comparedToValue);
            }

            return string.Equals(Normalize(rawValue), comparedToValue, StringComparison.InvariantCultureIgnoreCase);
        }

        public static string? GetFirstSimilar(string rawValue, params string[] allowedValues)
        {
            var valuesCount = allowedValues.Length;

            for (var i = 0; i < valuesCount; i++)
            {
                var candidate = allowedValues[i];

                if (AreSimilar(rawValue, candidate))
                {
                    return candidate;
                }
            }

            return null;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static string[] DeMultiplex(string rawValue)
        {
            var result = rawValue.Split(MultixplexCharacter, StringSplitOptions.RemoveEmptyEntries);
            var count = result.Length;

            for (var i = 0; i < count; i++)
            {
                result[i] = Normalize(result[i]);
            }

            return result;
        }

    }
}
