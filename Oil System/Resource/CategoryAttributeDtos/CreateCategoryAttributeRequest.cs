using FluentValidation;

namespace Oil_System.Resource.CategoryAttributeDtos
{
    public class CreateCategoryAttributeRequest
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string UniteType { get; set; } = string.Empty;
        public string UniteLabel { get; set; } = string.Empty;
        public Guid CategoryId { get; set; }
    }

    public class CreateCategoryAttributeRequestValidator : AbstractValidator<CreateCategoryAttributeRequest>
    {
        public CreateCategoryAttributeRequestValidator()
        {
            RuleFor(x => x.Name).NotEmpty().WithMessage("Attribute name is required.");
            RuleFor(x => x.CategoryId).NotEmpty().WithMessage("Category ID is required.");
        }
    }
}
