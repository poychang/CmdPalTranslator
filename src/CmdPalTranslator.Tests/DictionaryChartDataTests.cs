using CmdPalTranslator.Core.Models;
using CmdPalTranslator.Core.Services;
using System.Text.Json;

namespace CmdPalTranslator.Tests
{
    [TestClass]
    [TestCategory("Unit")]
    public sealed class DictionaryChartDataTests
    {
        [TestMethod]
        public void CreatesCountsAndTextSummaryForKnownPartsOfSpeech()
        {
            TranslationEntry[] entries =
            [
                Entry("translation", "Translation", "noun"),
                Entry("first", "Dictionary", " noun "),
                Entry("second", "Dictionary", "NOUN"),
                Entry("third", "Dictionary", "verb"),
                Entry("unknown", "Dictionary", null),
                Entry("", "Dictionary", "verb"),
            ];

            DictionaryChartData? chart = DictionaryChartData.Create(entries);
            Assert.IsNotNull(chart);
            using JsonDocument document = JsonDocument.Parse(chart.ToJson("詞性", "This response"));
            JsonElement root = document.RootElement;
            Assert.AreEqual("詞性", root.GetProperty("title").GetString());
            Assert.AreEqual("This response", root.GetProperty("description").GetString());
            Assert.AreEqual("noun: 2  \nverb: 1", root.GetProperty("summary").GetString());
            JsonElement bars = root.GetProperty("bars");
            Assert.AreEqual(2, bars.GetArrayLength());
            Assert.AreEqual("noun", bars[0].GetProperty("x").GetString());
            Assert.AreEqual(2, bars[0].GetProperty("y").GetInt32());
            Assert.AreEqual("verb", bars[1].GetProperty("x").GetString());
            Assert.AreEqual(1, bars[1].GetProperty("y").GetInt32());
        }

        [TestMethod]
        public void DoesNotCreateChartWithoutTwoKnownPartsOfSpeech()
        {
            Assert.IsNull(DictionaryChartData.Create([]));
            Assert.IsNull(DictionaryChartData.Create([Entry("translation", "Translation", null)]));
            Assert.IsNull(DictionaryChartData.Create([
                Entry("first", "Dictionary", "noun"),
                Entry("second", "Dictionary", " NOUN "),
                Entry("third", "Dictionary", "  "),
            ]));
        }

        [TestMethod]
        public void SerializesLabelsAsJsonWithoutIncludingTranslationText()
        {
            DictionaryChartData? chart = DictionaryChartData.Create([
                Entry("private input", "Dictionary", "noun\"\\\n"),
                Entry("private output", "Dictionary", "verb"),
            ]);
            Assert.IsNotNull(chart);
            string json = chart.ToJson("Title", "Description");
            using JsonDocument document = JsonDocument.Parse(json);
            Assert.AreEqual("noun\"\\", document.RootElement.GetProperty("bars")[0].GetProperty("x").GetString());
            Assert.IsFalse(json.Contains("private", StringComparison.Ordinal));
        }

        private static TranslationEntry Entry(string title, string category, string? partOfSpeech)
            => new(title, "", title, Category: category, PartOfSpeech: partOfSpeech);
    }
}
