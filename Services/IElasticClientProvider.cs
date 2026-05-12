using Nest;

namespace Search_API.Services
{
    public interface IElasticClientProvider
    {
        ElasticClient Client { get; }
        string IndexName { get; }
    }
}
