using System.Windows;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.AI;
using Forethought.Core.Services;

namespace Forethought
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public static IChatClient ChatClient { get; private set; } = null!;
        public static SemanticSearchService SearchService { get; private set; } = null!;
        public static RagService RagService { get; private set; } = null!;
        public static string ConnectionString { get; private set; } = string.Empty;

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            IConfiguration config = new ConfigurationBuilder().AddUserSecrets<App>().Build();

            ConnectionString = AiServiceFactory.GetConnectionString(config);

            ChatClient = AiServiceFactory.CreateChatClient(config);

            var embeddingGenerator = AiServiceFactory.CreateEmbeddingGenerator(config);

            SearchService = new SemanticSearchService(embeddingGenerator, ConnectionString);

            RagService = new RagService(SearchService, ChatClient);


        }
    }

}
