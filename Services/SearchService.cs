using Microsoft.AspNetCore.Mvc;
using Search_API.Interfaces;
using Search_API.Models;

namespace Search_API.Services
{
    public class SearchService : ISearchService
    {
        private readonly IElasticClientProvider _elasticProvider;

        public SearchService(IElasticClientProvider elasticProvider)
        {
            _elasticProvider = elasticProvider;
        }

        public async Task<IActionResult> GetAll()
        {
            var client = _elasticProvider.Client;

            var result = await client.SearchAsync<Hotel>(s => s
                .Query(q => q.MatchAll())
                .Size(10000)
            );

            if (!result.IsValid)
                return new ObjectResult(result.OriginalException.Message) { StatusCode = 500 };

            return new OkObjectResult(result.Documents);
        }

        public async Task<IActionResult> Search(string? city, int? rating)
        {
            var client = _elasticProvider.Client;
            Console.WriteLine("Search parameters - City: {0}, Rating: {1}", city, rating);
            rating ??= 10;

            Nest.ISearchResponse<Hotel> result;

            if (city is null)
            {
                result = await client.SearchAsync<Hotel>(s => s
                    .Query(q =>
                        q.MatchAll() &&
                        q.Range(p => p.Field(f => f.Rating).GreaterThanOrEquals(rating))
                    )
                );
            }
            else
            {
                result = await client.SearchAsync<Hotel>(s => s
                    .Query(q =>
                        q.Prefix(p => p.Field(f => f.City).Value(city ?? string.Empty).CaseInsensitive()) &&
                        q.Range(p => p.Field(f => f.Rating).GreaterThanOrEquals(rating))
                    )
                );
            }

            if (!result.IsValid)
            {
                Console.WriteLine(result.OriginalException.Message);
                return new ObjectResult(result.OriginalException.Message) { StatusCode = StatusCodes.Status500InternalServerError };
            }

            return new OkObjectResult(result.Hits.Select(x => x.Source).ToList());
        }
    }
}