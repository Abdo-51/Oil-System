using AutoMapper;
using FluentValidation;
using Oil_System.BaseInterface;
using Oil_System.Contract.BaseResponse;
using Oil_System.Contract.Pagination;
using Oil_System.Models;
using Oil_System.Resource.CategoryAttributeDtos;

namespace Oil_System.Service
{
    #region Interfaces
    public interface ICategoryAttributeService
    {
        Task<BaseResponse<PagedResult<CategoryAttributeDto>>> GetAllCategoryAttributesAsync(SearchCategoryAttributesRequest request);
        Task<BaseResponse<CategoryAttributeDto>> GetCategoryAttributeByIdAsync(Guid id);
        Task<BaseResponse<List<CategoryAttributeDto>>> GetAttributesByCategoryIdAsync(Guid categoryId);
        Task<BaseResponse<bool>> CreateCategoryAttributeAsync(CreateCategoryAttributeRequest request);
        Task<BaseResponse<bool>> UpdateCategoryAttributeAsync(UpdateCategoryAttributeRequest request);
        Task<BaseResponse<bool>> DeleteCategoryAttributeAsync(Guid id);
    }
    #endregion

    #region Implementations
    public class CategoryAttributeService : ResponseHandler, ICategoryAttributeService
    {
        #region Fields
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IValidator<CreateCategoryAttributeRequest> _createValidator;
        private readonly IValidator<UpdateCategoryAttributeRequest> _updateValidator;
        #endregion

        #region Constructor
        public CategoryAttributeService(IUnitOfWork unitOfWork, IMapper mapper, IValidator<CreateCategoryAttributeRequest> createValidator, IValidator<UpdateCategoryAttributeRequest> updateValidator)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _createValidator = createValidator;
            _updateValidator = updateValidator;
        }
        #endregion

        #region Methods
        public async Task<BaseResponse<PagedResult<CategoryAttributeDto>>> GetAllCategoryAttributesAsync(SearchCategoryAttributesRequest request)
        {
            request.AddCategoryAttributeFilter();
            var attributes = await _unitOfWork.categoryAttributeRepository.GetAllAsync(request);

            if (attributes == null || !attributes.Items.Any())
            {
                return BadRequest<PagedResult<CategoryAttributeDto>>("No category attributes found.");
            }

            var result = _mapper.Map<PagedResult<CategoryAttributeDto>>(attributes);
            return Success(result);
        }

        public async Task<BaseResponse<CategoryAttributeDto>> GetCategoryAttributeByIdAsync(Guid id)
        {
            var attribute = await _unitOfWork.categoryAttributeRepository.GetByIdAsync(id);
            if (attribute == null)
            {
                return BadRequest<CategoryAttributeDto>("Category attribute not found.");
            }

            var result = _mapper.Map<CategoryAttributeDto>(attribute);
            return Success(result);
        }

        public async Task<BaseResponse<List<CategoryAttributeDto>>> GetAttributesByCategoryIdAsync(Guid categoryId)
        {
            var category = await _unitOfWork.categoryRepository.GetByIdAsync(categoryId);
            if (category == null)
            {
                return BadRequest<List<CategoryAttributeDto>>("Category not found.");
            }

            // Attributes are loaded through the Category -> Attributes relationship (lazy loading)
            var result = _mapper.Map<List<CategoryAttributeDto>>(category.Attributes.ToList());
            return Success(result);
        }

        public async Task<BaseResponse<bool>> CreateCategoryAttributeAsync(CreateCategoryAttributeRequest request)
        {
            var validationResult = await _createValidator.ValidateAsync(request);
            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
                return BadRequest<bool>(string.Join("; ", errors));
            }

            var category = await _unitOfWork.categoryRepository.GetByIdAsync(request.CategoryId);
            if (category == null)
            {
                return BadRequest<bool>("Category not found.");
            }

            var attributeEntity = _mapper.Map<CategoryAttribute>(request);
            await _unitOfWork.categoryAttributeRepository.AddAsync(attributeEntity);

            var result = await _unitOfWork.CommitChanges();
            if (!result)
            {
                return BadRequest<bool>("Failed to create category attribute.");
            }

            return Success(true);
        }

        public async Task<BaseResponse<bool>> UpdateCategoryAttributeAsync(UpdateCategoryAttributeRequest request)
        {
            var validationResult = await _updateValidator.ValidateAsync(request);
            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
                return BadRequest<bool>(string.Join("; ", errors));
            }

            var attributeEntity = await _unitOfWork.categoryAttributeRepository.GetByIdAsync(request.Id);
            if (attributeEntity == null)
            {
                return BadRequest<bool>("Category attribute not found.");
            }

            var category = await _unitOfWork.categoryRepository.GetByIdAsync(request.CategoryId);
            if (category == null)
            {
                return BadRequest<bool>("Category not found.");
            }

            _mapper.Map(request, attributeEntity);
            await _unitOfWork.categoryAttributeRepository.UpdateAsync(attributeEntity);

            var result = await _unitOfWork.CommitChanges();
            if (!result)
            {
                return BadRequest<bool>("Failed to update category attribute.");
            }

            return Success(true);
        }

        public async Task<BaseResponse<bool>> DeleteCategoryAttributeAsync(Guid id)
        {
            var attributeEntity = await _unitOfWork.categoryAttributeRepository.GetByIdAsync(id);
            if (attributeEntity == null)
            {
                return BadRequest<bool>("Category attribute not found.");
            }

            await _unitOfWork.categoryAttributeRepository.DeleteAsync(attributeEntity.Id);

            var result = await _unitOfWork.CommitChanges();
            if (!result)
            {
                return BadRequest<bool>("Failed to delete category attribute.");
            }

            return Success(true);
        }
        #endregion
    }
    #endregion
}
