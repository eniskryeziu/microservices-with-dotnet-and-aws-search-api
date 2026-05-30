using Nest;

namespace Search_API.Interfaces
{
    public interface IElasticClientProvider
    {
        ElasticClient Client { get; }
        string IndexName { get; }
    }
}
