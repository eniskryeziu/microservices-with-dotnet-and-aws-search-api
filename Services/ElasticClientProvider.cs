using Nest;
using Microsoft.Extensions.Options;
using Search_API.Models;
using Search_API.Interfaces;

namespace Search_API.Services
{
    public class ElasticClientProvider : IElasticClientProvider
    {
        public ElasticClient Client { get; }
        public string IndexName { get; }

        public ElasticClientProvider(IOptions<ElasticSearchSettings> options)
        {
            var settings = options.Value;
            IndexName = settings.IndexName;

            var conSett = new ConnectionSettings(new Uri(settings.Host))
                .DefaultIndex(IndexName)
                .BasicAuthentication(settings.Username, settings.Password)
                .DefaultMappingFor<Hotel>(m => m.IdProperty(p => p.Id));

            Client = new ElasticClient(conSett);
        }
    }
}
