using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Oil_System.Contract;
using Oil_System.Resource.CategoryAttributeDtos;
using Oil_System.Service;

namespace Oil_System.Controllers
{
    [Authorize]
    [ApiController]
    public class CategoryAttributesController : AppControllerBase
    {
        #region Fields
        private readonly ICategoryAttributeService _categoryAttributeService;
        #endregion

        #region Constructor
        public CategoryAttributesController(ICategoryAttributeService categoryAttributeService)
        {
            _categoryAttributeService = categoryAttributeService;
        }
        #endregion

        #region Methods
        [Authorize(Roles = "Admin, Cashier")]
        [HttpPost(ApiRoute.CategoryAttribute.GetAllCategoryAttributes)]
        public async Task<IActionResult> GetAllCategoryAttributes(SearchCategoryAttributesRequest request)
        {
            var attributes = await _categoryAttributeService.GetAllCategoryAttributesAsync(request);
            return Ok(attributes);
        }

        [HttpPost(ApiRoute.CategoryAttribute.GetCategoryAttributeById)]
        public async Task<IActionResult> GetCategoryAttributeById(Guid id)
        {
            var attribute = await _categoryAttributeService.GetCategoryAttributeByIdAsync(id);
            return Ok(attribute);
        }

        [HttpPost(ApiRoute.CategoryAttribute.GetAttributesByCategoryId)]
        public async Task<IActionResult> GetAttributesByCategoryId(Guid categoryId)
        {
            var attributes = await _categoryAttributeService.GetAttributesByCategoryIdAsync(categoryId);
            return Ok(attributes);
        }

        [HttpPost(ApiRoute.CategoryAttribute.CreateCategoryAttribute)]
        public async Task<IActionResult> CreateCategoryAttribute(CreateCategoryAttributeRequest request)
        {
            var attribute = await _categoryAttributeService.CreateCategoryAttributeAsync(request);
            return Ok(attribute);
        }

        [HttpPost(ApiRoute.CategoryAttribute.UpdateCategoryAttribute)]
        public async Task<IActionResult> UpdateCategoryAttribute(UpdateCategoryAttributeRequest request)
        {
            var attribute = await _categoryAttributeService.UpdateCategoryAttributeAsync(request);
            return Ok(attribute);
        }

        [HttpPost(ApiRoute.CategoryAttribute.DeleteCategoryAttribute)]
        public async Task<IActionResult> DeleteCategoryAttribute(Guid id)
        {
            var attribute = await _categoryAttributeService.DeleteCategoryAttributeAsync(id);
            return Ok(attribute);
        }
        #endregion
    }
}
