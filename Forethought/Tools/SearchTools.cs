using System.ComponentModel;
using System.Text;

namespace Forethought.Tools
{
    public static class SearchTools
    {
        [Description("Search the Forethought database for relevant investment and educational information.")]
        public static async Task<string> SearchInvestments(
            [Description("Investment-related question or search query")] string query)
        {
            
            var results = await App.SearchService.SearchAsync(query, 5);    //  Breakpoint for testing semantic search tool execution.

            StringBuilder message = new StringBuilder();

            foreach (var result in results)
            {
                if (result.Distance <= 0.60)
                {
                    message.AppendLine(result.Title);
                    message.AppendLine(result.Content);
                    message.AppendLine($"Source: {result.Source}");
                    message.AppendLine();
                }
            }

            if (message.Length == 0)
            {
                return "Not enough relevant information was found.";
            }

            return message.ToString();
        }
    }
}