using Microsoft.AspNetCore.Mvc;
using Search_API.Models;

namespace Search_API.Interfaces
{
    public interface ISearchService
    {
        Task<IActionResult> GetAll();
        Task<IActionResult> Search(string? city, int? rating);
    }
}
