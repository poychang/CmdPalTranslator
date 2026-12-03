using CmdPalTranslator.Core.Models;
using System.Globalization;
using System.Text.Json.Nodes;

namespace CmdPalTranslator.Core.Services
{
    internal sealed class DictionaryChartData
    {
        private readonly IReadOnlyList<(string PartOfSpeech, int Count)> _counts;

        private DictionaryChartData(IReadOnlyList<(string PartOfSpeech, int Count)> counts)
        {
            _counts = counts;
        }

        public static DictionaryChartData? Create(IReadOnlyList<TranslationEntry> entries)
        {
            List<(string PartOfSpeech, int Count)> counts = entries
                .Where(entry => string.Equals(entry.Category, "Dictionary", StringComparison.Ordinal)
                    && !string.IsNullOrWhiteSpace(entry.PartOfSpeech)
                    && !string.IsNullOrWhiteSpace(entry.Title))
                .GroupBy(entry => entry.PartOfSpeech!.Trim(), StringComparer.OrdinalIgnoreCase)
                .Select(group => (PartOfSpeech: group.Key, Count: group.Count()))
                .ToList();

            return counts.Count >= 2 ? new DictionaryChartData(counts) : null;
        }

        public string ToJson(string title, string description)
        {
            JsonArray bars = [];
            foreach ((string partOfSpeech, int count) in _counts)
            {
                JsonNode bar = new JsonObject { ["x"] = partOfSpeech, ["y"] = count };
                bars.Add(bar);
            }

            return new JsonObject
            {
                ["title"] = title,
                ["description"] = description,
                ["summary"] = string.Join("  \n", _counts.Select(count =>
                    $"{count.PartOfSpeech}: {count.Count.ToString(CultureInfo.InvariantCulture)}")),
                ["bars"] = bars,
            }.ToJsonString();
        }
    }
}
