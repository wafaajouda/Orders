using Microsoft.AspNetCore.Mvc;
using Orders.Core.Dtos;
using Orders.Core.ViewModels;
using Orders.Infrastructure.Services.Categories;
using Orders.Infrastructure.Services.Resturants;

namespace Orders.API.Controllers
{
    public class ResturantController : BaseController
    {
        private readonly IResturantService _resturantService;
        
        public ResturantController(IResturantService resturantService)
        {
            _resturantService = resturantService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(string? searchKey)
        {
            var categories = await _resturantService.GetAll(searchKey);
            return Ok(GetResponse(categories));
        }

        [HttpGet]
        public async Task<IActionResult> NearMe()
        {
            var resturant = await _resturantService.NearMe(UserId);
            return Ok(GetResponse(resturant));
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody]CreateResturantDto dto)
        {
            var savedId = await _resturantService.Create(dto);
            return Ok(GetResponse(savedId));
        }
    }
}
