using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Nest;
using Polly;
using Polly.CircuitBreaker;
using Search_API.Interfaces;
using Search_API.Models;
using Search_API.Services;

namespace Search_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SearchController : ControllerBase
    {
        private readonly IElasticClientProvider _elasticProvider;
        private readonly ISearchService _searchService;
        private static readonly AsyncCircuitBreakerPolicy _circuitBreakerPolicy = Polly.Policy.Handle<Exception>().CircuitBreakerAsync(3, TimeSpan.FromSeconds(30));

        public SearchController(IElasticClientProvider elasticProvider, ISearchService searchService)
        {
            _elasticProvider = elasticProvider;
            _searchService = searchService;
        }

        [HttpGet("all")]
        public async Task<IActionResult> GetAll() => await _searchService.GetAll();

        [HttpGet]
        public async Task<IActionResult> Search(string? city, int? rating)
        {
            try
            {
                var actionResult = await _circuitBreakerPolicy.ExecuteAsync(async () =>
                {
                    return await _searchService.Search(city, rating);
                });

                return actionResult;
            }
            catch (BrokenCircuitException)
            {
                return StatusCode(StatusCodes.Status503ServiceUnavailable, "Search service is currently unavailable. Please try again later.");
            }

        }
    }
}
