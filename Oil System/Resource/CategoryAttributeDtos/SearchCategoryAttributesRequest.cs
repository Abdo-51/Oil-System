using Oil_System.Contract.Pagination;
using Oil_System.Models;

namespace Oil_System.Resource.CategoryAttributeDtos
{
    public class SearchCategoryAttributesRequest : PagedRequest<CategoryAttribute>
    {
        public string? Name { get; set; }

        public void AddCategoryAttributeFilter()
        {
            if (!string.IsNullOrEmpty(Name))
            {
                FilterBy.Add(x => x.Name.Contains(Name));
            }
        }
    }
}
