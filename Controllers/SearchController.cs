using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Nest;
using Search_API.Models;
using Search_API.Services;

namespace Search_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SearchController : ControllerBase
    {
        private readonly IElasticClientProvider _elasticProvider;

        public SearchController(IElasticClientProvider elasticProvider)
        {
            _elasticProvider = elasticProvider;
        }

        [HttpGet("all")]
        public async Task<IActionResult> GetAll()
        {
            var client = _elasticProvider.Client;

            var result = await client.SearchAsync<Hotel>(s => s
                .Query(q => q.MatchAll())
                .Size(10000)
            );

            if (!result.IsValid)
            {
                return StatusCode(500, result.OriginalException.Message);
            }

            return Ok(result.Documents);
        }

        [HttpGet]
        public async Task<IActionResult> Search(string? city, int? rating)
        {
            var client = _elasticProvider.Client;
            Console.WriteLine("Search parameters - City: {0}, Rating: {1}", city, rating);
            rating ??= 10;

            ISearchResponse<Hotel> result;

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

                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    result.OriginalException.Message);
            }

            return Ok(result.Hits.Select(x => x.Source).ToList());
        }
    }
}
