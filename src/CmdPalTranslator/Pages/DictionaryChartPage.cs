using CmdPalTranslator.Core.Services;
using Microsoft.CommandPalette.Extensions;
using Microsoft.CommandPalette.Extensions.Toolkit;

namespace CmdPalTranslator.Pages
{
    internal sealed partial class DictionaryChartPage : ContentPage
    {
        private readonly FormContent _chart;

        public DictionaryChartPage(DictionaryChartData chartData)
        {
            Title = LocalizationService.Instance.Get("Page.DictionaryChart.Title");
            Name = LocalizationService.Instance.Get("Page.DictionaryChart.Action");
            Icon = new IconInfo("\uE9D2");
            _chart = new FormContent
            {
                TemplateJson = """
                {
                  "$schema": "http://adaptivecards.io/schemas/adaptive-card.json",
                  "type": "AdaptiveCard",
                  "version": "1.6",
                  "body": [
                    { "type": "TextBlock", "text": "${title}", "size": "medium", "weight": "bolder", "wrap": true },
                    { "type": "TextBlock", "text": "${description}", "wrap": true },
                    {
                      "type": "Chart.HorizontalBar",
                      "displayMode": "AbsoluteNoAxis",
                      "data": "${bars}",
                      "fallback": "drop"
                    },
                    { "type": "TextBlock", "text": "${summary}", "wrap": true }
                  ]
                }
                """,
                DataJson = chartData.ToJson(Title, LocalizationService.Instance.Get("Page.DictionaryChart.Description")),
            };
        }

        public override IContent[] GetContent() => [_chart];
    }
}
